
using SistemaControleAcademicoTp5.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SistemaControleAcademicoTp5.Data.Configurations
{
    public class FrequenciaConfiguration : IEntityTypeConfiguration<Frequencia>
    {
        public void Configure(EntityTypeBuilder<Frequencia> builder)
        {
            builder.ToTable("frequencias");

            builder.HasKey(f => f.Id);

            builder.Property(f => f.Id).HasColumnName("id");

            builder.HasOne(f => f.Aluno).WithMany(a => a.Frequencias);

            builder.HasOne(f => f.Turma).WithMany(t => t.Frequencias);

            builder.Property(f => f.Percentual).HasColumnName("percentual");
        }
    }
}
