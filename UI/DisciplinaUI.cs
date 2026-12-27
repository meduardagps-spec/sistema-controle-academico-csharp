using System;
using System.Collections.Generic;
using SistemaControleAcademicoTp5.Models;
using SistemaControleAcademicoTp5.Service;

namespace SistemaControleAcademicoTp5.UI
{
    public class DisciplinaUI
    {
        private readonly DisciplinaService service;

        public DisciplinaUI(DisciplinaService service)
        {
            this.service = service;
        }

        public void CriarDisciplina(Disciplina disciplina)
        {
            try
            {
                service.Adicionar(disciplina);
                Console.WriteLine("Disciplina cadastrada com sucesso!");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void ExibirDisciplinas()
        {
            var disciplinas = service.ListarTodos();

            if (disciplinas == null || disciplinas.Count == 0)
            {
                Console.WriteLine("Não há disciplinas cadastradas");
                return;
            }

            Console.WriteLine("------Disciplinas--------");

            foreach (var disciplina in disciplinas)
            {
                Console.WriteLine(disciplina);
            }
        }

        public void ExcluirDisciplina(int id)
        {
            try
            {
                service.Excluir(id);
                Console.WriteLine("Disciplina excluída com sucesso!");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void ExibirTurmasDaDisciplina(int idDisciplina)
        {
            try
            {
                List<Turma> turmas = service.ListarTurmasDaDisciplina(idDisciplina);

                if (turmas.Count == 0)
                {
                    Console.WriteLine("Esta disciplina não está alocada em nenhuma turma.");
                    return;
                }

                Console.WriteLine("------Turmas da Disciplina--------");

                foreach (var turma in turmas)
                {
                    Console.WriteLine(turma);
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
