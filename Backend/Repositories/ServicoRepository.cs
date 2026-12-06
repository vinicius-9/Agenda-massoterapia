using BemEstarAgenda.Data;
using BemEstarAgenda.Entities;
using Microsoft.EntityFrameworkCore;

namespace BemEstarAgenda.Repositories;

public class ServicoRepository(AppDbContext db) : RepositorioBase(db)
{
    public Task<List<Servico>> Listar(int terapeutaId) =>
        Db.Servicos
            .Include(s => s.Especialidade)
            .Where(s => s.TerapeutaId == terapeutaId)
            .OrderBy(s => s.Especialidade.Nome)
            .ToListAsync();

    public Task<Servico?> ObterDoTerapeuta(int terapeutaId, int servicoId) =>
        Db.Servicos.FirstOrDefaultAsync(s => s.Id == servicoId && s.TerapeutaId == terapeutaId);

    public Task<Servico?> ObterDoTerapeutaPorEspecialidade(int terapeutaId, int especialidadeId) =>
        Db.Servicos.FirstOrDefaultAsync(s => s.TerapeutaId == terapeutaId && s.EspecialidadeId == especialidadeId);

    public Task<bool> Existe(int terapeutaId, int especialidadeId) =>
        Db.Servicos.AnyAsync(s => s.TerapeutaId == terapeutaId && s.EspecialidadeId == especialidadeId);

    public async Task RemoverDoTerapeutaPorEspecialidades(int terapeutaId, IEnumerable<int> especialidadesIds)
    {
        var servicos = await Db.Servicos
            .Where(s => s.TerapeutaId == terapeutaId && especialidadesIds.Contains(s.EspecialidadeId))
            .ToListAsync();

        if (servicos.Count == 0)
            return;

        Db.Servicos.RemoveRange(servicos);
    }

    public void Adicionar(Servico servico) => Db.Servicos.Add(servico);
}
