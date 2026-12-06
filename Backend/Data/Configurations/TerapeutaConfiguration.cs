using BemEstarAgenda.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BemEstarAgenda.Data.Configurations;

public class TerapeutaEspecialidadeConfiguration : IEntityTypeConfiguration<TerapeutaEspecialidade>
{
    public void Configure(EntityTypeBuilder<TerapeutaEspecialidade> tabela)
    {
        tabela.ToTable("terapeuta_especialidade");
        tabela.HasKey(x => new { x.TerapeutaId, x.EspecialidadeId });

        tabela.HasOne(x => x.Terapeuta)
            .WithMany(t => t.Especialidades)
            .HasForeignKey(x => x.TerapeutaId)
            .OnDelete(DeleteBehavior.Cascade);

        tabela.HasOne(x => x.Especialidade)
            .WithMany()
            .HasForeignKey(x => x.EspecialidadeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}