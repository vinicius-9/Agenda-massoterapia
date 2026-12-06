using BemEstarAgenda.DTOs;
using BemEstarAgenda.Entities;
using BemEstarAgenda.Exceptions;
using BemEstarAgenda.Repositories;

namespace BemEstarAgenda.Services;

public class AgendamentoService(
    AgendamentoRepository agendamentos,
    ClienteRepository clientes,
    ServicoRepository servicos)
{
    public async Task<List<AgendamentoResponse>> Listar(int terapeutaId, string modo, DateTime dia)
    {
        DateTime? inicio = null, fim = null;

        if (modo != "todos")
        {
            inicio = modo == "semana" ? dia.AddDays(-(((int)dia.DayOfWeek + 6) % 7)) : dia;
            fim = inicio.Value.AddDays(modo == "semana" ? 7 : 1);
        }

        return (await agendamentos.Listar(terapeutaId, inicio, fim)).Select(Mapear).ToList();
    }

    public async Task Criar(int terapeutaId, AgendamentoRequest requisicao)
    {
        var servico = await servicos.ObterDoTerapeuta(terapeutaId, requisicao.ServicoId);
        var clienteValido = await clientes.Pertence(terapeutaId, requisicao.ClienteId);

        if (servico is null || !clienteValido || requisicao.DataHora is not DateTime inicio)
            throw new RegraNegocioException("Selecione cliente, serviço e horário.");

        RegraNegocioException.Se(
            await HaConflito(terapeutaId, inicio, servico.DuracaoMinutos, null),
            "Esse horário conflita com outro agendamento.");

        agendamentos.Adicionar(new Agendamento
        {
            TerapeutaId = terapeutaId,
            ClienteId = requisicao.ClienteId,
            ServicoId = requisicao.ServicoId,
            DataHora = inicio
        });
        await agendamentos.Salvar();
    }

    public async Task AlterarStatus(int terapeutaId, int agendamentoId, StatusRequest requisicao)
    {
        var status = requisicao.Status ?? "";
        RegraNegocioException.Se(!StatusAgendamento.Validos.Contains(status), "Status inválido.");

        var agendamento = await agendamentos.ObterDoTerapeuta(terapeutaId, agendamentoId);
        RegraNegocioException.Se(agendamento is null, "Agendamento não encontrado.", StatusCodes.Status404NotFound);

        if (status != StatusAgendamento.Cancelado)
        {
            RegraNegocioException.Se(
                await HaConflito(terapeutaId, agendamento!.DataHora, agendamento.Servico.DuracaoMinutos, agendamento.Id),
                "Esse horário já está ocupado por outro agendamento.");
        }

        agendamento!.Status = status;
        await agendamentos.Salvar();
    }

   
    async Task<bool> HaConflito(int terapeutaId, DateTime inicio, int minutos, int? ignorarId)
    {
        var fim = inicio.AddMinutes(minutos);
        var proximos = await agendamentos.ListarProximos(terapeutaId, inicio, fim, ignorarId);
        return proximos.Any(a => a.DataHora < fim && a.DataHora.AddMinutes(a.Servico.DuracaoMinutos) > inicio);
    }


    static AgendamentoResponse Mapear(Agendamento a) =>
        new(a.Id, a.ClienteId, a.Cliente.Nome, a.ServicoId, a.Servico.Especialidade.Nome,
            a.Servico.DuracaoMinutos, a.DataHora, a.Status);
}

    
