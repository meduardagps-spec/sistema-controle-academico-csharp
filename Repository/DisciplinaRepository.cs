using SistemaControleAcademicoTp5.Models;
using SistemaControleAcademicoTp5.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace SistemaControleAcademicoTp5.Repository
{
    public class DisciplinaRepository
    {
        private readonly AcademicoContext context;

        public DisciplinaRepository(AcademicoContext context)
        {
            this.context = context;
        }

        public void Adicionar(Disciplina disciplina)
        {
            context.Disciplinas.Add(disciplina);
            context.SaveChanges();
        }

        public List<Disciplina> ListarTodos()
        {
            return context.Disciplinas
                .Include(d => d.PreRequisitos)
                .ToList();
        }

        public Disciplina BuscarPorId(int id)
        {
            return context.Disciplinas.Include(d => d.PreRequisitos).FirstOrDefault(d => d.Id == id);
        }

        public void Atualizar(Disciplina disciplina)
        {
            context.Disciplinas.Update(disciplina);
            context.SaveChanges();
        }

        public void Excluir(int id)
        {
            Disciplina disciplina = BuscarPorId(id);

            if (disciplina != null)
            {
                context.Disciplinas.Remove(disciplina);
                context.SaveChanges();
            }
        }
    }
}
