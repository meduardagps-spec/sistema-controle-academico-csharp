using SistemaControleAcademicoTp5.Models;
using SistemaControleAcademicoTp5.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace SistemaControleAcademicoTp5.Repository
{
    public class FrequenciaRepository
    {
        private readonly AcademicoContext context;

        public FrequenciaRepository(AcademicoContext context)
        {
            this.context = context;
        }

        public void Adicionar(Frequencia frequencia)
        {
            context.Frequencias.Add(frequencia);
            context.SaveChanges();
        }

        public List<Frequencia> ListarTodos()
        {
            return context.Frequencias
                .Include(f => f.Aluno)
                .Include(f => f.Turma)
                    .ThenInclude(t => t.Disciplina)
                .Include(f => f.Turma)
                    .ThenInclude(t => t.Alunos)
                .ToList();
        }

        public Frequencia BuscarPorAlunoETurma(int idAluno, int idTurma)
        {
            return context.Frequencias.Include(f => f.Aluno).Include(f => f.Turma).ThenInclude(t => t.Disciplina)
                .Include(f => f.Turma)
                .ThenInclude(t => t.Alunos)
                .FirstOrDefault(f =>
                    f.Aluno.Id == idAluno &&
                    f.Turma.Id == idTurma);
        }

        public void Atualizar(Frequencia frequencia)
        {
            Frequencia existente = context.Frequencias.Find(frequencia.Id);

            if (existente != null)
            {
                existente.Percentual = frequencia.Percentual;

                context.SaveChanges();
            }
        }
    }
}