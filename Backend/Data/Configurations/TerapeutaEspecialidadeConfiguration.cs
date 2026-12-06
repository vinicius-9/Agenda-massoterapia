using BemEstarAgenda.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BemEstarAgenda.Data.Configurations;

public class TerapeutaConfiguration : IEntityTypeConfiguration<Terapeuta>
{
    public void Configure(EntityTypeBuilder<Terapeuta> tabela)
    {
        tabela.ToTable("terapeuta");
        tabela.Property(t => t.Nome).HasMaxLength(150).IsRequired();
        tabela.Property(t => t.Email).HasMaxLength(150).IsRequired();
        tabela.Property(t => t.SenhaHash).HasMaxLength(255).IsRequired();
        tabela.Property(t => t.CodigoRecuperacaoHash).HasMaxLength(64);
        tabela.HasIndex(t => t.Email).IsUnique();
    }
}