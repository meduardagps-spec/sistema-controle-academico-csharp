
using System;
using System.Collections.Generic;
using SistemaControleAcademicoTp5.Models;
using SistemaControleAcademicoTp5.Service;

namespace SistemaControleAcademicoTp5.UI
{
    public class TurmaUI
    {
        private readonly TurmaService turmaService;
        private readonly AlunoService alunoService;
        private readonly ProfessorService professorService;
        private readonly DisciplinaService disciplinaService;
        private readonly NotasService notasService;
        private readonly FrequenciaService frequenciaService;

        public TurmaUI(
            TurmaService turmaService,
            AlunoService alunoService,
            ProfessorService professorService,
            DisciplinaService disciplinaService,
            NotasService notasService,
            FrequenciaService frequenciaService)
        {
            this.turmaService = turmaService;
            this.alunoService = alunoService;
            this.professorService = professorService;
            this.disciplinaService = disciplinaService;
            this.notasService = notasService;
            this.frequenciaService = frequenciaService;
        }

        public void CriarTurma(Turma turma)
        {
            try
            {
                turmaService.Adicionar(turma);
                Console.WriteLine("Turma cadastrada com sucesso!");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void ExibirTurmaFormatada(Turma turma)
        {
            Console.WriteLine(turma);
        }

        public void ExibirTurmas()
        {
            var turmas = turmaService.ListarTodos();

            if (turmas == null || turmas.Count == 0)
            {
                Console.WriteLine("Não há turmas cadastradas");
                return;
            }

            Console.WriteLine("------Turmas--------");

            foreach (var turma in turmas)
            {
                ExibirTurmaFormatada(turma);
            }

            Console.WriteLine();
        }

        public void MatricularAluno(int idTurma, int idAluno)
        {
            try
            {
                Turma turma = turmaService.BuscarPorId(idTurma);
                Aluno aluno = alunoService.BuscarPorId(idAluno);

                turmaService.MatricularAluno(turma, aluno);

                Console.WriteLine("Aluno matriculado com sucesso!");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void AbrirTurma(int idTurma)
        {
            try
            {
                Turma turma = turmaService.BuscarPorId(idTurma);

                turmaService.AbrirTurma(turma);

                Console.WriteLine("Turma aberta com sucesso!");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void AlocarProfessor(int idTurma, int idProfessor)
        {
            try
            {
                Turma turma = turmaService.BuscarPorId(idTurma);
                Professor professor = professorService.BuscarPorId(idProfessor);

                turmaService.AlocarProfessor(turma, professor);

                Console.WriteLine("Professor alocado com sucesso!");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void AlocarDisciplina(int idTurma, int idDisciplina)
        {
            try
            {
                Turma turma = turmaService.BuscarPorId(idTurma);
                Disciplina disciplina = disciplinaService.BuscarPorId(idDisciplina);

                turmaService.AlocarDisciplina(turma, disciplina);

                Console.WriteLine("Disciplina alocada com sucesso!");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void ExibirPauta(int idTurma)
        {
            try
            {
                List<Notas> notas = notasService.ListarTodos()
                    .FindAll(n => n.Turma != null && n.Turma.Id == idTurma);

                List<Frequencia> frequencias = frequenciaService.ListarTodos()
                    .FindAll(f => f.Turma != null && f.Turma.Id == idTurma);

                if (notas.Count == 0 && frequencias.Count == 0)
                {
                    Console.WriteLine("Nenhum registro encontrado na pauta.");
                    return;
                }

                Console.WriteLine("------Pauta da Turma--------");

                Console.WriteLine("\nNOTAS:");

                if (notas.Count == 0)
                {
                    Console.WriteLine("Nenhuma nota registrada.");
                }

                foreach (var nota in notas)
                {
                    Console.WriteLine(
                        $"Aluno: {nota.Aluno} | " +
                        $"P1: {nota.NotaP1?.ToString("F1") ?? "Não lançada"} | " +
                        $"P2: {nota.NotaP2?.ToString("F1") ?? "Não lançada"} | " +
                        $"P3: {nota.NotaP3?.ToString("F1") ?? "Não lançada"} | " +
                        $"Média: {nota.Media?.ToString("F1") ?? "Não calculada"} | " +
                        $"Situação: {nota.Situacao}");
                }

                Console.WriteLine("\nFREQUÊNCIAS:");

                if (frequencias.Count == 0)
                {
                    Console.WriteLine("Nenhuma frequência registrada.");
                }

                foreach (var frequencia in frequencias)
                {
                    Console.WriteLine(
                        $"Aluno: {frequencia.Aluno} | " +
                        $"Frequência: {frequencia.Percentual?.ToString("F1") ?? "Não lançada"}%");
                }

                Console.WriteLine();
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void ExcluirTurma(int idTurma)
        {
            try
            {
                turmaService.Excluir(idTurma);
                Console.WriteLine("Turma excluída com sucesso!");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}

