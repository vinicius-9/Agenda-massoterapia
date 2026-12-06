using BemEstarAgenda.DTOs;
using BemEstarAgenda.Entities;
using BemEstarAgenda.Exceptions;
using BemEstarAgenda.Repositories;

namespace BemEstarAgenda.Services;

public class ClienteService(ClienteRepository clientes)
{
    public async Task<List<ClienteResponse>> Listar(int terapeutaId, string? busca) =>
        (await clientes.Listar(terapeutaId, busca)).Select(Mapear).ToList();

    public async Task<ClienteResponse> Criar(int terapeutaId, ClienteRequest requisicao)
    {
        var nome = (requisicao.Nome ?? "").Trim();
        var telefone = (requisicao.Telefone ?? "").Trim();

        RegraNegocioException.Se(nome == "" || telefone == "", "Informe nome e telefone.");
        RegraNegocioException.Se(await clientes.TelefoneExiste(terapeutaId, telefone), "Já existe um cliente com esse telefone.");

        var cliente = new Cliente
        {
            TerapeutaId = terapeutaId,
            Nome = nome,
            Telefone = telefone,
            Observacoes = string.IsNullOrWhiteSpace(requisicao.Observacoes) ? null : requisicao.Observacoes.Trim()
        };

        clientes.Adicionar(cliente);
        await clientes.Salvar();
        return Mapear(cliente);
    }

    //
    public async Task Excluir(int terapeutaId, int clienteId)
    {
        var cliente = await clientes.ObterDoTerapeuta(terapeutaId, clienteId);
        RegraNegocioException.Se(cliente is null, "Cliente não encontrado.", StatusCodes.Status404NotFound);
        RegraNegocioException.Se(
            await clientes.TemAgendamentosAtivos(clienteId),
            "Este cliente tem agendamentos pendentes ou confirmados. Conclua ou cancele antes de excluir.");

        clientes.Remover(cliente!);
        await clientes.Salvar();
    }

    //

    static ClienteResponse Mapear(Cliente c) => new(c.Id, c.Nome, c.Telefone, c.Observacoes);
}