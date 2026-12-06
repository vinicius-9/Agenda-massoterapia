using BemEstarAgenda.Data;
using BemEstarAgenda.Entities;
using Microsoft.EntityFrameworkCore;

namespace BemEstarAgenda.Repositories;

public class AgendamentoRepository(AppDbContext db) : RepositorioBase(db)
{
    public Task<List<Agendamento>> Listar(int terapeutaId, DateTime? inicio, DateTime? fim)
    {
        var consulta = Db.Agendamentos
            .Include(a => a.Cliente)
            .Include(a => a.Servico).ThenInclude(s => s.Especialidade)
            .Where(a => a.TerapeutaId == terapeutaId);

        if (inicio is not null && fim is not null)
            consulta = consulta.Where(a => a.DataHora >= inicio && a.DataHora < fim);

        return consulta.OrderBy(a => a.DataHora).ToListAsync();
    }

    public Task<Agendamento?> ObterDoTerapeuta(int terapeutaId, int agendamentoId) =>
        Db.Agendamentos
            .Include(a => a.Servico)
            .FirstOrDefaultAsync(a => a.Id == agendamentoId && a.TerapeutaId == terapeutaId);

    public Task<List<Agendamento>> ListarProximos(int terapeutaId, DateTime inicio, DateTime fim, int? ignorarId) =>
        Db.Agendamentos
            .Include(a => a.Servico)
            .Where(a => a.TerapeutaId == terapeutaId
                        && a.Status != StatusAgendamento.Cancelado
                        && a.Id != ignorarId
                        && a.DataHora > inicio.AddHours(-3)
                        && a.DataHora < fim)
            .ToListAsync();

    public void Adicionar(Agendamento agendamento) => Db.Agendamentos.Add(agendamento);
}
