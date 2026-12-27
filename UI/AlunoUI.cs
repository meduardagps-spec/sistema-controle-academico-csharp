using System;
using System.Collections.Generic;
using SistemaControleAcademicoTp5.Models;
using SistemaControleAcademicoTp5.Service;

namespace SistemaControleAcademicoTp5.UI
{
    public class AlunoUI
    {
        private readonly AlunoService service;

        public AlunoUI(AlunoService service)
        {
            this.service = service;
        }

        public void CriarAluno(Aluno aluno)
        {
            try
            {
                service.Adicionar(aluno);
                Console.WriteLine("Aluno cadastrado com sucesso!");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void ExibirAlunoFormatado(Aluno aluno)
        {
            Console.WriteLine($"{aluno.Id} {aluno.Nome}");
        }

        public void ExibirAlunos()
        {
            var alunos = service.ListarTodos();

            if (alunos == null || alunos.Count == 0)
            {
                Console.WriteLine("Não há alunos cadastrados");
                return;
            }

            Console.WriteLine("------Alunos--------");

            foreach (var aluno in alunos)
            {
                ExibirAlunoFormatado(aluno);
            }

            Console.WriteLine();
        }

        public void ExcluirAluno(int id)
        {
            try
            {
                service.Excluir(id);
                Console.WriteLine("Aluno excluído com sucesso!");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void ExibirTurmasDoAluno(int idAluno)
        {
            try
            {
                List<Turma> turmas = service.ListarTurmasDoAluno(idAluno);

                if (turmas == null || turmas.Count == 0)
                {
                    Console.WriteLine("Este aluno não está matriculado em nenhuma turma.");
                    return;
                }

                Console.WriteLine("------Turmas do Aluno--------");

                foreach (var turma in turmas)
                {
                    Console.WriteLine(turma);
                }

                Console.WriteLine();
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
