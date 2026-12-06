using BemEstarAgenda.DTOs;
using BemEstarAgenda.Entities;
using BemEstarAgenda.Exceptions;
using BemEstarAgenda.Repositories;

namespace BemEstarAgenda.Services;

public class ServicoService(ServicoRepository servicos, EspecialidadeRepository especialidades)
{
    public async Task<List<ServicoResponse>> Listar(int terapeutaId) =>
        (await servicos.Listar(terapeutaId))
            .Select(s => new ServicoResponse(s.Id, s.EspecialidadeId, s.Especialidade.Nome, s.DuracaoMinutos, s.Preco))
            .ToList();

    public async Task<List<EspecialidadeResponse>> ListarOpcoes(int terapeutaId) =>
        (await especialidades.ListarDoTerapeuta(terapeutaId))
            .Select(e => new EspecialidadeResponse(e.Id, e.Nome, e.DuracaoPadrao, e.PrecoPadrao))
            .ToList();

    public async Task Criar(int terapeutaId, ServicoRequest requisicao)
    {
        RegraNegocioException.Se(
            !await especialidades.TerapeutaPossui(terapeutaId, requisicao.EspecialidadeId),
            "Escolha uma das suas especialidades.");
        RegraNegocioException.Se(requisicao.DuracaoMinutos <= 0 || requisicao.Preco < 0, "Informe duração e preço válidos.");

        var existente = await servicos.ObterDoTerapeutaPorEspecialidade(terapeutaId, requisicao.EspecialidadeId);
        if (existente is not null)
        {
            existente.DuracaoMinutos = requisicao.DuracaoMinutos;
            existente.Preco = requisicao.Preco;
            await servicos.Salvar();
            return;
        }

        servicos.Adicionar(new Servico
        {
            TerapeutaId = terapeutaId,
            EspecialidadeId = requisicao.EspecialidadeId,
            DuracaoMinutos = requisicao.DuracaoMinutos,
            Preco = requisicao.Preco
        });
        await servicos.Salvar();
    }
}
