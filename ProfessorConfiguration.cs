using SistemaControleAcademicoTp5.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SistemaControleAcademicoTp5.Data.Configurations
{
    public class ProfessorConfiguration : IEntityTypeConfiguration<Professor>
    {
        public void Configure(EntityTypeBuilder<Professor> builder)
        {

            builder.Property(p => p.Matricula).HasColumnName("matricula").HasMaxLength(20).IsRequired();

            builder.Property(p => p.Endereco).HasColumnName("endereco").HasMaxLength(20);

            builder.Property(p => p.Telefone).HasColumnName("telefone");

            builder.Property(p => p.Titulacao).HasColumnName("titulacao").HasMaxLength(20).IsRequired();

            builder.Property(p => p.FormaContratacao).HasColumnName("formaContratacao").HasMaxLength(100);

            builder.Property(p => p.CurriculoResumido).HasColumnName("curriculoResumido").HasMaxLength(100);

            builder.Property(p => p.DisponibilidadeHorario).HasColumnName("disponibilidadeHorario");

            builder.HasMany(p => p.Disciplinas).WithMany();

            builder.Property(p => p.Afastado).HasColumnName("afastado");

        }
    }
}