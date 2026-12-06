using BemEstarAgenda.Data;
using BemEstarAgenda.Entities;
using Microsoft.EntityFrameworkCore;

namespace BemEstarAgenda.Repositories;

public class EspecialidadeRepository(AppDbContext db) : RepositorioBase(db)
{
    public Task<List<Especialidade>> Listar() =>
        Db.Especialidades.OrderBy(e => e.Nome).ToListAsync();

    public Task<List<int>> IdsValidos(List<int> ids) =>
        Db.Especialidades.Where(e => ids.Contains(e.Id)).Select(e => e.Id).ToListAsync();

    public Task<Especialidade?> ObterPorId(int id) =>
        Db.Especialidades.FirstOrDefaultAsync(e => e.Id == id);

    public Task<List<Especialidade>> ListarDoTerapeuta(int terapeutaId) =>
        Db.TerapeutaEspecialidades
            .Where(x => x.TerapeutaId == terapeutaId)
            .Select(x => x.Especialidade)
            .OrderBy(e => e.Nome)
            .ToListAsync();

    public Task<bool> TerapeutaPossui(int terapeutaId, int especialidadeId) =>
        Db.TerapeutaEspecialidades.AnyAsync(x => x.TerapeutaId == terapeutaId && x.EspecialidadeId == especialidadeId);
}
