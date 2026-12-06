using BemEstarAgenda.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BemEstarAgenda.Data.Configurations;

public class ServicoConfiguration : IEntityTypeConfiguration<Servico>
{
    public void Configure(EntityTypeBuilder<Servico> tabela)
    {
        tabela.ToTable("servico", t =>
        {
            t.HasCheckConstraint("ck_servico_duracao", "duracao_minutos > 0");
            t.HasCheckConstraint("ck_servico_preco", "preco >= 0");
        });

        tabela.Property(s => s.Preco).HasPrecision(10, 2);

        tabela.HasOne<Terapeuta>()
            .WithMany()
            .HasForeignKey(s => s.TerapeutaId)
            .OnDelete(DeleteBehavior.Cascade);

        tabela.HasOne(s => s.Especialidade)
            .WithMany()
            .HasForeignKey(s => s.EspecialidadeId)
            .OnDelete(DeleteBehavior.Restrict);

        tabela.HasIndex(s => new { s.TerapeutaId, s.EspecialidadeId }).IsUnique();
    }
}
