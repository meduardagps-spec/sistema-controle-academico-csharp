
using SistemaControleAcademicoTp5.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SistemaControleAcademicoTp5.Data.Configurations
{
    public class NotasConfiguration : IEntityTypeConfiguration<Notas>
    {
        public void Configure(EntityTypeBuilder<Notas> builder)
        {
            builder.ToTable("notas");

            builder.HasKey(n => n.Id);

            builder.Property(n => n.Id).HasColumnName("id");

            builder.HasOne(n => n.Aluno).WithMany(a => a.Notas);

            builder.HasOne(n => n.Turma).WithMany(t => t.Notas);

            builder.Property(n => n.NotaP1).HasColumnName("nota1");

            builder.Property(n => n.NotaP2).HasColumnName("nota2");

            builder.Property(n => n.NotaP3).HasColumnName("nota3");

            builder.Property(n => n.Media).HasColumnName("media");

            builder.Property(n => n.Situacao).HasColumnName("situacao").HasMaxLength(20);
        }
    }
}
