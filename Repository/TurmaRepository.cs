using SistemaControleAcademicoTp5.Models;
using SistemaControleAcademicoTp5.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace SistemaControleAcademicoTp5.Repository
{
    public class TurmaRepository
    {
        private readonly AcademicoContext context;

        public TurmaRepository(AcademicoContext context)
        {
            this.context = context;
        }

        public void Adicionar(Turma turma)
        {
            context.Turmas.Add(turma);
            context.SaveChanges();
        }

        public List<Turma> ListarTodos()
        {
            return context.Turmas
                .Include(t => t.Professor)
                .Include(t => t.Disciplina)
                .Include(t => t.Alunos)
                .Include(t => t.Notas)
                .Include(t => t.Frequencias)
                .ToList();
        }

        public Turma BuscarPorId(int id)
        {
            return context.Turmas
                .Include(t => t.Professor)
                .Include(t => t.Disciplina)
                .Include(t => t.Alunos)
                .Include(t => t.Notas)
                .Include(t => t.Frequencias)
                .FirstOrDefault(t => t.Id == id);
        }

        public void Atualizar(Turma turma)
        {
            context.Turmas.Update(turma);
            context.SaveChanges();
        }

        public void Excluir(int id)
        {
            Turma turma = BuscarPorId(id);

            if (turma != null)
            {
                context.Turmas.Remove(turma);
                context.SaveChanges();
            }
        }
    }
}

