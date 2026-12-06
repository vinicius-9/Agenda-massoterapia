using System.Text.RegularExpressions;
using BemEstarAgenda.Entities;
using Microsoft.EntityFrameworkCore;

namespace BemEstarAgenda.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Terapeuta> Terapeutas => Set<Terapeuta>();
    public DbSet<Especialidade> Especialidades => Set<Especialidade>();
    public DbSet<TerapeutaEspecialidade> TerapeutaEspecialidades => Set<TerapeutaEspecialidade>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Servico> Servicos => Set<Servico>();
    public DbSet<Agendamento> Agendamentos => Set<Agendamento>();

    protected override void OnModelCreating(ModelBuilder modelo)
    {
        modelo.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        foreach (var entidade in modelo.Model.GetEntityTypes())
            foreach (var propriedade in entidade.GetProperties())
                propriedade.SetColumnName(SnakeCase(propriedade.Name));
    }

    static string SnakeCase(string nome) =>
        Regex.Replace(nome, "(?<=[a-z0-9])([A-Z])", "_$1").ToLowerInvariant();
}
