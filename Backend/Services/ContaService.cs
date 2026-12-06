using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using BemEstarAgenda.DTOs;
using BemEstarAgenda.Entities;
using BemEstarAgenda.Exceptions;
using BemEstarAgenda.Repositories;
using Microsoft.AspNetCore.Identity;

namespace BemEstarAgenda.Services;

public class ContaService(
    TerapeutaRepository terapeutas,
    EspecialidadeRepository especialidades,
    ServicoRepository servicos,
    IPasswordHasher<Terapeuta> hasher,
    EmailService envioEmail)
{
    const int ValidadeMinutos = 15;
    const int MaxTentativas = 5;
    const int IntervaloReenvioSegundos = 60;

    public async Task<PerfilResponse> Autenticar(LoginRequest requisicao)
    {
        var terapeuta = await terapeutas.ObterPorEmail(Normalizar(requisicao.Email));
        var senhaCorreta = terapeuta is not null &&
            hasher.VerifyHashedPassword(terapeuta, terapeuta.SenhaHash, requisicao.Senha ?? "") != PasswordVerificationResult.Failed;

        RegraNegocioException.Se(!senhaCorreta, "E-mail ou senha incorretos.", StatusCodes.Status401Unauthorized);
        return await ObterPerfil(terapeuta!.Id);
    }

    public async Task<PerfilResponse> Cadastrar(CadastroRequest requisicao)
    {
        var nome = (requisicao.Nome ?? "").Trim();
        var email = Normalizar(requisicao.Email);
        var senha = requisicao.Senha ?? "";

        RegraNegocioException.Se(nome == "", "Informe o nome.");
        RegraNegocioException.Se(email == "", "Informe o e-mail.");
        RegraNegocioException.Se(!EmailValido(email), "E-mail inválido.");
        RegraNegocioException.Se(senha == "", "Informe a senha.");
        RegraNegocioException.Se(senha.Length < 6, "A senha precisa ter pelo menos 6 caracteres.");
        RegraNegocioException.Se(await terapeutas.EmailExiste(email), "Esse e-mail já está cadastrado.");

        var terapeuta = new Terapeuta { Nome = nome, Email = email };
        terapeuta.SenhaHash = hasher.HashPassword(terapeuta, senha);

        foreach (var id in await especialidades.IdsValidos(requisicao.EspecialidadesIds ?? []))
            terapeuta.Especialidades.Add(new TerapeutaEspecialidade { EspecialidadeId = id });

        terapeutas.Adicionar(terapeuta);
        await terapeutas.Salvar();

        foreach (var id in await especialidades.IdsValidos(requisicao.EspecialidadesIds ?? []))
        {
            if (await servicos.ObterDoTerapeutaPorEspecialidade(terapeuta.Id, id) is not null)
                continue;

            var especialidade = await especialidades.ObterPorId(id);
            servicos.Adicionar(new Servico
            {
                TerapeutaId = terapeuta.Id,
                EspecialidadeId = id,
                DuracaoMinutos = especialidade?.DuracaoPadrao ?? 30,
                Preco = especialidade?.PrecoPadrao ?? 0m
            });
        }

        await servicos.Salvar();
        return Mapear(terapeuta);
    }

    public async Task SolicitarRecuperacao(SolicitarCodigoRequest requisicao)
    {
        var email = Normalizar(requisicao.Email);
        RegraNegocioException.Se(!EmailValido(email), "Informe um e-mail válido.");

        var terapeuta = await terapeutas.ObterPorEmail(email);
        if (terapeuta is null) return;

        if (terapeuta.CodigoRecuperacaoExpira is { } expiraAnterior &&
            expiraAnterior.AddMinutes(-ValidadeMinutos).AddSeconds(IntervaloReenvioSegundos) > DateTime.UtcNow)
            return;

        var codigo = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
        terapeuta.CodigoRecuperacaoHash = HashCodigo(terapeuta.Id, codigo);
        terapeuta.CodigoRecuperacaoExpira = DateTime.UtcNow.AddMinutes(ValidadeMinutos);
        terapeuta.CodigoRecuperacaoTentativas = 0;
        await terapeutas.Salvar();

        try
        {
            await envioEmail.Enviar(
                terapeuta.Email,
                "Código de recuperação de senha - Bem-Estar Agenda",
                $"Olá, {terapeuta.Nome}!\n\nSeu código de confirmação é: {codigo}\nEle expira em {ValidadeMinutos} minutos.\n\nSe você não pediu a recuperação de senha, ignore este e-mail.");
        }
        catch
        {
            LimparCodigo(terapeuta);
            await terapeutas.Salvar();
            throw;
        }
    }

    public async Task RedefinirSenha(RecuperarRequest requisicao)
    {
        var email = Normalizar(requisicao.Email);
        var codigo = (requisicao.Codigo ?? "").Trim();
        var novaSenha = requisicao.NovaSenha ?? "";

        RegraNegocioException.Se(!EmailValido(email), "Informe o e-mail cadastrado.");
        RegraNegocioException.Se(codigo == "", "Informe o código recebido por e-mail.");
        RegraNegocioException.Se(novaSenha.Length < 6, "A senha precisa ter pelo menos 6 caracteres.");

        const string invalido = "Código inválido ou expirado. Peça um novo código.";

        var terapeuta = await terapeutas.ObterPorEmail(email);
        RegraNegocioException.Se(
            terapeuta is null ||
            terapeuta.CodigoRecuperacaoHash is null ||
            terapeuta.CodigoRecuperacaoExpira is null ||
            terapeuta.CodigoRecuperacaoExpira < DateTime.UtcNow,
            invalido);

        var atual = terapeuta!;

        if (atual.CodigoRecuperacaoTentativas >= MaxTentativas)
        {
            LimparCodigo(atual);
            await terapeutas.Salvar();
            throw new RegraNegocioException(invalido);
        }

        var correto = CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(HashCodigo(atual.Id, codigo)),
            Encoding.UTF8.GetBytes(atual.CodigoRecuperacaoHash!));

        if (!correto)
        {
            atual.CodigoRecuperacaoTentativas++;
            if (atual.CodigoRecuperacaoTentativas >= MaxTentativas)
                LimparCodigo(atual);
            await terapeutas.Salvar();
            throw new RegraNegocioException(invalido);
        }

        atual.SenhaHash = hasher.HashPassword(atual, novaSenha);
        LimparCodigo(atual);
        await terapeutas.Salvar();
    }

    public async Task<PerfilResponse> ObterPerfil(int terapeutaId)
    {
        var terapeuta = await terapeutas.ObterComEspecialidades(terapeutaId);
        RegraNegocioException.Se(terapeuta is null, "Usuário não encontrado.", StatusCodes.Status404NotFound);
        return Mapear(terapeuta!);
    }

    public async Task<PerfilResponse> AtualizarPerfil(int terapeutaId, PerfilRequest requisicao)
    {
        var nome = (requisicao.Nome ?? "").Trim();
        var senhaAtual = requisicao.SenhaAtual ?? "";
        var novaSenha = requisicao.NovaSenha ?? "";

        RegraNegocioException.Se(nome == "", "O nome não pode ficar vazio.");

        var terapeuta = await terapeutas.ObterComEspecialidades(terapeutaId);
        RegraNegocioException.Se(terapeuta is null, "Usuário não encontrado.", StatusCodes.Status404NotFound);
        var atual = terapeuta!;

        string? novoHash = null;

        //

        if (!string.IsNullOrWhiteSpace(novaSenha))
        {
            RegraNegocioException.Se(string.IsNullOrWhiteSpace(senhaAtual), "Informe sua senha atual para alterar a senha.");
            RegraNegocioException.Se(novaSenha.Length < 6, "A nova senha precisa ter pelo menos 6 caracteres.");
            var senhaCorreta = hasher.VerifyHashedPassword(atual, atual.SenhaHash, senhaAtual) != PasswordVerificationResult.Failed;
            RegraNegocioException.Se(!senhaCorreta, "A senha atual está incorreta.");
            novoHash = hasher.HashPassword(atual, novaSenha);
        }

        //

        var ids = await especialidades.IdsValidos(requisicao.EspecialidadesIds ?? []);

        atual.Nome = nome;

        if (novoHash is not null)
            atual.SenhaHash = novoHash;

        var idsRemovidos = atual.Especialidades
            .Where(e => !ids.Contains(e.EspecialidadeId))
            .Select(e => e.EspecialidadeId)
            .ToList();

        terapeutas.RemoverEspecialidades(atual.Especialidades.Where(e => !ids.Contains(e.EspecialidadeId)).ToList());
        foreach (var id in ids.Where(i => atual.Especialidades.All(e => e.EspecialidadeId != i)))
            atual.Especialidades.Add(new TerapeutaEspecialidade { EspecialidadeId = id });

        if (idsRemovidos.Count > 0)
            await servicos.RemoverDoTerapeutaPorEspecialidades(terapeutaId, idsRemovidos);

        foreach (var id in ids)
        {
            if (await servicos.ObterDoTerapeutaPorEspecialidade(terapeutaId, id) is not null)
                continue;

            var especialidade = await especialidades.ObterPorId(id);
            servicos.Adicionar(new Servico
            {
                TerapeutaId = terapeutaId,
                EspecialidadeId = id,
                DuracaoMinutos = especialidade?.DuracaoPadrao ?? 30,
                Preco = especialidade?.PrecoPadrao ?? 0m
            });
        }

        await terapeutas.Salvar();
        await servicos.Salvar();
        return Mapear(atual);
    }

    public async Task<List<EspecialidadeResponse>> ListarEspecialidades() =>
        (await especialidades.Listar())
            .Select(e => new EspecialidadeResponse(e.Id, e.Nome, e.DuracaoPadrao, e.PrecoPadrao))
            .ToList();

    static PerfilResponse Mapear(Terapeuta t) =>
        new(t.Id, t.Nome, t.Email, t.Especialidades.Select(e => e.EspecialidadeId).ToList());

    static string HashCodigo(int terapeutaId, string codigo) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes($"{terapeutaId}:{codigo}"))).ToLowerInvariant();

    static void LimparCodigo(Terapeuta t)
    {
        t.CodigoRecuperacaoHash = null;
        t.CodigoRecuperacaoExpira = null;
        t.CodigoRecuperacaoTentativas = 0;
    }

    static string Normalizar(string? email) => (email ?? "").Trim().ToLowerInvariant();

    static bool EmailValido(string email) => Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
}