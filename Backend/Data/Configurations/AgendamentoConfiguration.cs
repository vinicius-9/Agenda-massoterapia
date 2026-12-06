using BemEstarAgenda.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BemEstarAgenda.Data.Configurations;

public class AgendamentoConfiguration : IEntityTypeConfiguration<Agendamento>
{
    public void Configure(EntityTypeBuilder<Agendamento> tabela)
    {
        tabela.ToTable("agendamento", t =>
            t.HasCheckConstraint("ck_agendamento_status", "status IN ('pendente', 'confirmado', 'concluido', 'cancelado')"));

        tabela.Property(a => a.Status).HasMaxLength(12).IsRequired();

        tabela.HasOne<Terapeuta>()
            .WithMany()
            .HasForeignKey(a => a.TerapeutaId)
            .OnDelete(DeleteBehavior.Cascade);

        tabela.HasOne(a => a.Cliente)
            .WithMany()
            .HasForeignKey(a => a.ClienteId)
            .OnDelete(DeleteBehavior.Cascade);

        tabela.HasOne(a => a.Servico)
            .WithMany()
            .HasForeignKey(a => a.ServicoId)
            .OnDelete(DeleteBehavior.Restrict);

        tabela.HasIndex(a => new { a.TerapeutaId, a.DataHora })
            .IsUnique()
            .HasFilter("status <> 'cancelado'");
    }
}
