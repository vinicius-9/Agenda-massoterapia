using BemEstarAgenda.Data;

namespace BemEstarAgenda.Repositories;

public abstract class RepositorioBase(AppDbContext db)
{
    protected AppDbContext Db { get; } = db;

    public Task Salvar() => Db.SaveChangesAsync();
}
