using SistemaControleAcademicoTp5.Models;
using SistemaControleAcademicoTp5.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace SistemaControleAcademicoTp5.Repository
{
    public class NotasRepository
    {
        private readonly AcademicoContext context;

        public NotasRepository(AcademicoContext context)
        {
            this.context = context;
        }

        public void Adicionar(Notas notas)
        {
            context.Notas.Add(notas);
            context.SaveChanges();
        }

        public List<Notas> ListarTodos()
        {
            return context.Notas
                .Include(n => n.Aluno)
                    .ThenInclude(a => a.DisciplinasConcluidas)
                .Include(n => n.Turma)
                    .ThenInclude(t => t.Disciplina)
                .Include(n => n.Turma)
                    .ThenInclude(t => t.Alunos)
                .ToList();
        }

        public Notas BuscarPorAlunoETurma(int idAluno, int idTurma)
        {
            return context.Notas.Include(n => n.Aluno).ThenInclude(a => a.DisciplinasConcluidas).Include(n => n.Turma)
                .ThenInclude(t => t.Disciplina)
                .Include(n => n.Turma)
                 .ThenInclude(t => t.Alunos)
                .FirstOrDefault(n =>
                    n.Aluno.Id == idAluno &&
                    n.Turma.Id == idTurma);
        }

        public void Atualizar(Notas notas)
        {
            Notas existente = context.Notas.Find(notas.Id);

            if (existente != null)
            {
                existente.NotaP1 = notas.NotaP1;
                existente.NotaP2 = notas.NotaP2;
                existente.NotaP3 = notas.NotaP3;
                existente.Media = notas.Media;
                existente.Situacao = notas.Situacao;

                context.SaveChanges();
            }
        }
    }
}