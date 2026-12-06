using BemEstarAgenda.Data;
using BemEstarAgenda.Entities;
using Microsoft.EntityFrameworkCore;

namespace BemEstarAgenda.Repositories;

public class ClienteRepository(AppDbContext db) : RepositorioBase(db)
{
    public Task<List<Cliente>> Listar(int terapeutaId, string? busca)
    {
        var consulta = Db.Clientes.Where(c => c.TerapeutaId == terapeutaId);

        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim().ToLower();
            consulta = consulta.Where(c => c.Nome.ToLower().Contains(termo) || c.Telefone.Contains(termo));
        }

        return consulta.OrderBy(c => c.Nome).ToListAsync();
    }

    public Task<bool> TelefoneExiste(int terapeutaId, string telefone) =>
        Db.Clientes.AnyAsync(c => c.TerapeutaId == terapeutaId && c.Telefone == telefone);

    public Task<bool> Pertence(int terapeutaId, int clienteId) =>
        Db.Clientes.AnyAsync(c => c.Id == clienteId && c.TerapeutaId == terapeutaId);

    public Task<Cliente?> ObterDoTerapeuta(int terapeutaId, int clienteId) =>
        Db.Clientes.FirstOrDefaultAsync(c => c.Id == clienteId && c.TerapeutaId == terapeutaId);

    public Task<bool> TemAgendamentosAtivos(int clienteId) =>
        Db.Agendamentos.AnyAsync(a => a.ClienteId == clienteId
            && (a.Status == StatusAgendamento.Pendente || a.Status == StatusAgendamento.Confirmado));

    public void Adicionar(Cliente cliente) => Db.Clientes.Add(cliente);

    public void Remover(Cliente cliente) => Db.Clientes.Remove(cliente);
}