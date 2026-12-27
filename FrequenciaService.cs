using SistemaControleAcademicoTp5.Models;
using SistemaControleAcademicoTp5.Repository;
using System;
using System.Collections.Generic;

namespace SistemaControleAcademicoTp5.Service
{
    public class FrequenciaService
    {
        private readonly FrequenciaRepository frequenciaRepository;
        private readonly NotasService notasService;

        public FrequenciaService(
            FrequenciaRepository frequenciaRepository,
            NotasService notasService)
        {
            this.frequenciaRepository = frequenciaRepository;
            this.notasService = notasService;
        }

        private void ValidarFrequencia(Frequencia frequencia)
        {
            if (frequencia == null)
            {
                throw new ArgumentNullException(
                    nameof(frequencia), "Frequência inválida");
            }

            if (frequencia.Aluno == null)
            {
                throw new ArgumentException(
                    "A frequência precisa estar associada a um aluno");
            }

            if (frequencia.Turma == null)
            {
                throw new ArgumentException(
                    "A frequência precisa estar associada a uma turma");
            }
        }

        private void ValidarPercentual(double? percentual)
        {
            if (percentual.HasValue &&
                (percentual.Value < 0 || percentual.Value > 100))
            {
                throw new ArgumentException(
                    "A frequência deve estar entre 0 e 100");
            }
        }

        public void Adicionar(Frequencia frequencia)
        {
            ValidarFrequencia(frequencia);
            ValidarPercentual(frequencia.Percentual);

            if (!frequencia.Turma.Alunos.Contains(frequencia.Aluno))
            {
                throw new ArgumentException(
                    "O aluno não está matriculado nesta turma");
            }

            if (frequenciaRepository.BuscarPorAlunoETurma(
                frequencia.Aluno.Id, frequencia.Turma.Id) != null)
            {
                throw new ArgumentException(
                    "Já existe frequência registrada para este aluno nesta turma");
            }

            frequenciaRepository.Adicionar(frequencia);

            notasService.AtualizarSituacaoPorAlunoETurma(
                frequencia.Aluno.Id, frequencia.Turma.Id);
        }

        public List<Frequencia> ListarTodos()
        {
            return frequenciaRepository.ListarTodos();
        }

        public Frequencia BuscarPorAlunoETurma(int idAluno, int idTurma)
        {
            if (idAluno <= 0 || idTurma <= 0)
            {
                throw new ArgumentException(
                    "ID do aluno ou da turma inválido");
            }

            Frequencia frequencia =
                frequenciaRepository.BuscarPorAlunoETurma(idAluno, idTurma);

            if (frequencia == null)
            {
                throw new ArgumentException("Frequência não encontrada");
            }

            return frequencia;
        }

        public void RegistrarFrequencia(
            Frequencia frequencia, double? percentual)
        {
            ValidarFrequencia(frequencia);
            ValidarPercentual(percentual);

            frequencia.Percentual = percentual;

            frequenciaRepository.Atualizar(frequencia);

            notasService.AtualizarSituacaoPorAlunoETurma(
                frequencia.Aluno.Id, frequencia.Turma.Id);
        }
    }
}