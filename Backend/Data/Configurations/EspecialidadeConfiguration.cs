using BemEstarAgenda.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BemEstarAgenda.Data.Configurations;

public class EspecialidadeConfiguration : IEntityTypeConfiguration<Especialidade>
{
    public void Configure(EntityTypeBuilder<Especialidade> tabela)
    {
        tabela.ToTable("especialidade");
        tabela.Property(e => e.Nome).HasMaxLength(100).IsRequired();
        tabela.Property(e => e.PrecoPadrao).HasPrecision(10, 2);
        tabela.HasIndex(e => e.Nome).IsUnique();

        tabela.HasData(
            new Especialidade { Id = 1, Nome = "Massagem relaxante", DuracaoPadrao = 60, PrecoPadrao = 150m },
            new Especialidade { Id = 2, Nome = "Drenagem linfática", DuracaoPadrao = 60, PrecoPadrao = 160m },
            new Especialidade { Id = 3, Nome = "Massagem modeladora", DuracaoPadrao = 50, PrecoPadrao = 140m });
    }
}
