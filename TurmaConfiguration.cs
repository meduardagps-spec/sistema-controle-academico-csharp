using SistemaControleAcademicoTp5.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SistemaControleAcademicoTp5.Data.Configurations
{
    public class TurmaConfiguration : IEntityTypeConfiguration<Turma>
    {
        public void Configure(EntityTypeBuilder<Turma> builder)
        {
            builder.ToTable("turmas");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.Id).HasColumnName("id");

            builder.Property(t => t.Nome)
                .HasColumnName("nome")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(t => t.Periodo).HasColumnName("periodo");

            builder.Property(t => t.Horario).HasColumnName("horario");

            builder.Property(t => t.Local).HasColumnName("local").IsRequired();

            builder.HasOne(t => t.Professor).WithMany().OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(t => t.Disciplina).WithMany();

            builder.Property(t => t.Aberta).HasColumnName("aberta");
        }
    }
}
