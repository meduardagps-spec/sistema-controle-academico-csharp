using System;
using System.Collections.Generic;
using SistemaControleAcademicoTp5.Models;
using SistemaControleAcademicoTp5.Service;

namespace SistemaControleAcademicoTp5.UI
{
    public class ProfessorUI
    {
        private readonly ProfessorService service;

        public ProfessorUI(ProfessorService service)
        {
            this.service = service;
        }

        public void CriarProfessor(Professor professor)
        {
            try
            {
                service.Adicionar(professor);
                Console.WriteLine("Professor cadastrado com sucesso!");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void ExibirProfessores()
        {
            var professores = service.ListarTodos();

            if (professores == null || professores.Count == 0)
            {
                Console.WriteLine("Não há professores cadastrados");
                return;
            }

            Console.WriteLine("------Professores--------");

            foreach (var professor in professores)
            {
                Console.WriteLine(professor);
            }
        }

        public void ExcluirProfessor(int id)
        {
            try
            {
                service.Excluir(id);
                Console.WriteLine("Professor excluído com sucesso!");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void ExibirTurmasDoProfessor(int idProfessor)
        {
            try
            {
                List<Turma> turmas = service.ListarTurmasDoProfessor(idProfessor);

                if (turmas.Count == 0)
                {
                    Console.WriteLine("Este professor não está alocado em nenhuma turma.");
                    return;
                }

                Console.WriteLine("------Turmas do Professor--------");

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
