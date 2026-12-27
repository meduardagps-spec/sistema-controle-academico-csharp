using SistemaControleAcademicoTp5.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SistemaControleAcademicoTp5.Data.Configurations
{
    public class DisciplinaConfiguration : IEntityTypeConfiguration<Disciplina>
    {
        public void Configure(EntityTypeBuilder<Disciplina> builder)
        {
            builder.ToTable("disciplinas");

            builder.HasKey(d => d.Id);

            builder.Property(d => d.Id).HasColumnName("id");

            builder.Property(d => d.Codigo).HasColumnName("codigo").HasMaxLength(20).IsRequired();

            builder.Property(d => d.Nome).HasColumnName("nome").HasMaxLength(100).IsRequired();

            builder.Property(d => d.CargaHoraria).HasColumnName("cargaHoraria");

            builder.Property(d => d.NumeroCreditos).HasColumnName("numeroCreditos");

            builder.Property(d => d.Descricao).HasColumnName("descricao").HasMaxLength(100);

            builder.HasMany(a => a.PreRequisitos);
        }
    }
}
