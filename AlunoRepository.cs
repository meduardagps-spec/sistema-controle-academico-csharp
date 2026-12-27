using SistemaControleAcademicoTp5.Models;
using SistemaControleAcademicoTp5.Data;
using System.Collections.Generic;
using System.Linq;

namespace SistemaControleAcademicoTp5.Repository
{
    public class AlunoRepository
    {
        private readonly AcademicoContext context;

        public AlunoRepository(AcademicoContext context)
        {
            this.context = context;
        }

        public void Adicionar(Aluno aluno)
        {
            context.Alunos.Add(aluno);
            context.SaveChanges();
        }

        public List<Aluno> ListarTodos()
        {
            return context.Alunos.ToList();
        }

        public Aluno BuscarPorId(int id)
        {
            return context.Alunos.Find(id);
        }

        public void Atualizar(Aluno aluno)
        {
            context.Alunos.Update(aluno);
            context.SaveChanges();
        }

        public void Excluir(int id)
        {
            Aluno aluno = BuscarPorId(id);

            if (aluno != null)
            {
                context.Alunos.Remove(aluno);
                context.SaveChanges();
            }
        }
    }
}
