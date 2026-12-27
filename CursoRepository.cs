using SistemaControleAcademicoTp5.Models;
using SistemaControleAcademicoTp5.Data;
using System.Collections.Generic;
using System.Linq;

namespace SistemaControleAcademicoTp5.Repository
{
    public class CursoRepository
    {
        private readonly AcademicoContext context;

        public CursoRepository(AcademicoContext context)
        {
            this.context = context;
        }

        public void Adicionar(Curso curso)
        {
            context.Cursos.Add(curso);
            context.SaveChanges();
        }

        public List<Curso> ListarTodos()
        {
            return context.Cursos.ToList();
        }

        public Curso BuscarPorId(int id)
        {
            return context.Cursos.Find(id);
        }

        public void Atualizar(Curso curso)
        {
            context.Cursos.Update(curso);
            context.SaveChanges();
        }

        public void Excluir(int id)
        {
            Curso curso = BuscarPorId(id);

            if (curso != null)
            {
                context.Cursos.Remove(curso);
                context.SaveChanges();
            }
        }
    }
}

