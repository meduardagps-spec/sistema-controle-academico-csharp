using Microsoft.EntityFrameworkCore;
using SistemaControleAcademicoTp5.Models;
using SistemaControleAcademicoTp5.Data.Configurations;

namespace SistemaControleAcademicoTp5.Data
{
    public class AcademicoContext : DbContext
    {
        public AcademicoContext()
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=SistemaControleAcademico;Trusted_Connection=True;MultipleActiveResultSets=true");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new AlunoConfiguration());
            modelBuilder.ApplyConfiguration(new ProfessorConfiguration());
            modelBuilder.ApplyConfiguration(new DisciplinaConfiguration());
            modelBuilder.ApplyConfiguration(new TurmaConfiguration());
            modelBuilder.ApplyConfiguration(new UsuarioConfiguration());
            modelBuilder.ApplyConfiguration(new NotasConfiguration());
            modelBuilder.ApplyConfiguration(new FrequenciaConfiguration());
            modelBuilder.ApplyConfiguration(new CursoConfiguration());
        }

        public DbSet<Aluno> Alunos { get; set; }
        public DbSet<Professor> Professores { get; set; }
        public DbSet<Disciplina> Disciplinas { get; set; }
        public DbSet<Turma> Turmas { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Notas> Notas { get; set; }
        public DbSet<Frequencia> Frequencias { get; set; }
        public DbSet<Curso> Cursos { get; set; }
    }
}