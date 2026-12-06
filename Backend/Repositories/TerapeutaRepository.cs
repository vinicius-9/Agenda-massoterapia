using BemEstarAgenda.Data;
using BemEstarAgenda.Entities;
using Microsoft.EntityFrameworkCore;

namespace BemEstarAgenda.Repositories;

public class TerapeutaRepository(AppDbContext db) : RepositorioBase(db)
{
    public Task<Terapeuta?> ObterPorEmail(string email) =>
        Db.Terapeutas.FirstOrDefaultAsync(t => t.Email == email);

    public Task<Terapeuta?> ObterComEspecialidades(int id) =>
        Db.Terapeutas.Include(t => t.Especialidades).FirstOrDefaultAsync(t => t.Id == id);

    public Task<bool> EmailExiste(string email) =>
        Db.Terapeutas.AnyAsync(t => t.Email == email);

    public void Adicionar(Terapeuta terapeuta) => Db.Terapeutas.Add(terapeuta);

    public void RemoverEspecialidades(List<TerapeutaEspecialidade> itens) => Db.TerapeutaEspecialidades.RemoveRange(itens);
}