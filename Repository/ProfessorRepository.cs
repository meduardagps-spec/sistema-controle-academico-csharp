using SistemaControleAcademicoTp5.Models;
using SistemaControleAcademicoTp5.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace SistemaControleAcademicoTp5.Repository
{
    public class ProfessorRepository
    {
        private readonly AcademicoContext context;

        public ProfessorRepository(AcademicoContext context)
        {
            this.context = context;
        }

        public void Adicionar(Professor professor)
        {
            context.Professores.Add(professor);
            context.SaveChanges();
        }

        public List<Professor> ListarTodos()
        {
            return context.Professores
                .Include(p => p.Disciplinas)
                .ToList();
        }

        public Professor BuscarPorId(int id)
        {
            return context.Professores.Include(p => p.Disciplinas).FirstOrDefault(p => p.Id == id);
        }

        public void Atualizar(Professor professor)
        {
            context.Professores.Update(professor);
            context.SaveChanges();
        }

        public void Excluir(int id)
        {
            Professor professor = BuscarPorId(id);

            if (professor != null)
            {
                context.Professores.Remove(professor);
                context.SaveChanges();
            }
        }
    }
}
