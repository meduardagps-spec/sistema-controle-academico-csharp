using SistemaControleAcademicoTp5.Models;
using SistemaControleAcademicoTp5.Repository;
using System;
using System.Collections.Generic;

namespace SistemaControleAcademicoTp5.Service
{
    public class NotasService
    {
        private readonly NotasRepository notasRepository;
        private readonly FrequenciaRepository frequenciaRepository;

        public NotasService(NotasRepository notasRepository, FrequenciaRepository frequenciaRepository)
        {
            this.notasRepository = notasRepository;
            this.frequenciaRepository = frequenciaRepository;
        }

        private void ValidarNotas(Notas notas)
        {
            if (notas == null)
            {
                throw new ArgumentNullException(nameof(notas), "Notas inválidas");
            }

            if (notas.Aluno == null)
            {
                throw new ArgumentException("As notas precisam estar associadas a um aluno");
            }

            if (notas.Turma == null)
            {
                throw new ArgumentException("As notas precisam estar associadas a uma turma");
            }
        }

        private void ValidarNota(double? nota)
        {
            if (nota.HasValue && (nota.Value < 0 || nota.Value > 10))
            {
                throw new ArgumentException("A nota deve estar entre 0 e 10");
            }
        }

        public void Adicionar(Notas notas)
        {
            ValidarNotas(notas);

            if (!notas.Turma.Alunos.Contains(notas.Aluno))
            {
                throw new ArgumentException("O aluno não está matriculado nesta turma");
            }

            if (notasRepository.BuscarPorAlunoETurma(
                notas.Aluno.Id, notas.Turma.Id) != null)
            {
                throw new ArgumentException("Já existem notas registradas para este aluno nesta turma");
            }

            notasRepository.Adicionar(notas);

            CalcularSituacao(notas);

            notasRepository.Atualizar(notas);
        }

        public List<Notas> ListarTodos()
        {
            return notasRepository.ListarTodos();
        }

        public Notas BuscarPorAlunoETurma(int idAluno, int idTurma)
        {
            if (idAluno <= 0 || idTurma <= 0)
            {
                throw new ArgumentException("ID do aluno ou da turma inválido");
            }

            Notas notas = notasRepository.BuscarPorAlunoETurma(idAluno, idTurma);

            if (notas == null)
            {
                throw new ArgumentException("Notas não encontradas");
            }

            return notas;
        }

        public void RegistrarNotas(Notas notas, double? notaP1, double? notaP2, double? notaP3)
        {
            ValidarNotas(notas);

            ValidarNota(notaP1);
            ValidarNota(notaP2);
            ValidarNota(notaP3);

            notas.NotaP1 = notaP1;
            notas.NotaP2 = notaP2;
            notas.NotaP3 = notaP3;

            CalcularSituacao(notas);

            notasRepository.Atualizar(notas);
        }

        public void AtualizarSituacaoPorAlunoETurma(int idAluno, int idTurma)
        {
            Notas notas = notasRepository.BuscarPorAlunoETurma(idAluno, idTurma);

            if (notas != null)
            {
                CalcularSituacao(notas);
                notasRepository.Atualizar(notas);
            }
        }

        private void RegistrarDisciplinaConcluida(Notas notas)
        {
            Disciplina disciplina = notas.Turma.Disciplina;

            if (disciplina == null)
            {
                throw new ArgumentException("A turma não possui uma disciplina");
            }

            bool aprovadoEmOutraTurma = false;

            foreach (Notas outrasNotas in notasRepository.ListarTodos())
            {
                if (outrasNotas.Id != notas.Id &&
                    outrasNotas.Aluno.Id == notas.Aluno.Id &&
                    outrasNotas.Turma.Disciplina != null &&
                    outrasNotas.Turma.Disciplina.Id == disciplina.Id &&
                    outrasNotas.Situacao == "Aprovado")
                {
                    aprovadoEmOutraTurma = true;
                    break;
                }
            }

            if (notas.Situacao == "Aprovado" || aprovadoEmOutraTurma)
            {
                if (!notas.Aluno.DisciplinasConcluidas.Exists(
                    d => d.Id == disciplina.Id))
                {
                    notas.Aluno.DisciplinasConcluidas.Add(disciplina);
                }
            }
            else
            {
                notas.Aluno.DisciplinasConcluidas.RemoveAll(
                    d => d.Id == disciplina.Id);
            }
        }

        private void CalcularSituacao(Notas notas)
        {
            Frequencia frequencia = frequenciaRepository.BuscarPorAlunoETurma(
                notas.Aluno.Id, notas.Turma.Id);

            if (!notas.NotaP1.HasValue || !notas.NotaP2.HasValue)
            {
                notas.Media = null;
                notas.Situacao = "Em andamento";
            }
            else
            {
                double media = (notas.NotaP1.Value +
                                notas.NotaP2.Value) / 2;

                notas.Media = media;

                if (media >= 7)
                {
                    notas.Situacao = "Aprovado";
                }
                else if (media >= 5)
                {
                    if (!notas.NotaP3.HasValue)
                    {
                        notas.Situacao = "Aguardando P3";
                    }
                    else
                    {
                        double mediaFinal = (notas.NotaP1.Value +
                                             notas.NotaP2.Value +
                                             notas.NotaP3.Value) / 3;

                        notas.Media = mediaFinal;

                        notas.Situacao = mediaFinal >= 6
                            ? "Aprovado"
                            : "Reprovado";
                    }
                }
                else
                {
                    notas.Situacao = "Reprovado por nota";
                }
            }

            if (frequencia != null &&
                frequencia.Percentual.HasValue &&
                frequencia.Percentual.Value < 75)
            {
                notas.Situacao = "Reprovado por frequência";
            }
            else if ((frequencia == null || !frequencia.Percentual.HasValue) &&
                     notas.Situacao == "Aprovado")
            {
                notas.Situacao = "Em andamento";
            }

            RegistrarDisciplinaConcluida(notas);
        }
    }
}