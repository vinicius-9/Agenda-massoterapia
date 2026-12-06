using BemEstarAgenda.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BemEstarAgenda.Data.Configurations;

public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> tabela)
    {
        tabela.ToTable("cliente");
        tabela.Property(c => c.Nome).HasMaxLength(150).IsRequired();
        tabela.Property(c => c.Telefone).HasMaxLength(20).IsRequired();

        tabela.HasOne<Terapeuta>()
            .WithMany()
            .HasForeignKey(c => c.TerapeutaId)
            .OnDelete(DeleteBehavior.Cascade);

        tabela.HasIndex(c => new { c.TerapeutaId, c.Telefone }).IsUnique();
    }
}
