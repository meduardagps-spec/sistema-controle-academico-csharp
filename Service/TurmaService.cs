using SistemaControleAcademicoTp5.Models;
using SistemaControleAcademicoTp5.Repository;
using System;
using System.Collections.Generic;

namespace SistemaControleAcademicoTp5.Service
{
    public class TurmaService
    {
        private readonly TurmaRepository turmaRepository;

        public TurmaService(TurmaRepository turmaRepository)
        {
            this.turmaRepository = turmaRepository;
        }

        private void ValidarTurma(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
            {
                throw new ArgumentException("O nome da turma não pode ser vazio");
            }

            if (nome.Trim().Length < 2)
            {
                throw new ArgumentException("O nome da turma deve ter pelo menos dois caracteres");
            }
        }

        private void ValidarMatricula(Turma turma, Aluno aluno)
        {
            if (turma == null)
            {
                throw new ArgumentNullException(nameof(turma), "Turma inválida");
            }

            if (aluno == null)
            {
                throw new ArgumentNullException(nameof(aluno), "Aluno inválido");
            }

            if (aluno.Excluido)
            {
                throw new InvalidOperationException("Aluno excluído não pode ser matriculado");
            }

            if (turma.Aberta)
            {
                throw new InvalidOperationException("Não é possível matricular alunos em uma turma aberta");
            }

            if (turma.Disciplina == null)
            {
                throw new ArgumentException("A turma não possui uma disciplina");
            }

            foreach (Disciplina preRequisito in turma.Disciplina.PreRequisitos)
            {
                bool possuiPreRequisito = false;

                foreach (Disciplina concluida in aluno.DisciplinasConcluidas)
                {
                    if (concluida.Id == preRequisito.Id)
                    {
                        possuiPreRequisito = true;
                        break;
                    }
                }

                if (!possuiPreRequisito)
                {
                    throw new ArgumentException("O aluno não possui todos os pré-requisitos necessários");
                }
            }

            if (turma.Alunos.Exists(a => a.Id == aluno.Id))
            {
                throw new ArgumentException("O aluno já está matriculado nesta turma");
            }

            if (turma.Alunos.Count >= 50)
            {
                throw new ArgumentException("A turma atingiu o limite de 50 alunos");
            }

            int totalCreditos = 0;

            foreach (Turma turmaMatriculada in aluno.Turmas)
            {
                if (turmaMatriculada.Periodo == turma.Periodo)
                {
                    totalCreditos += turmaMatriculada.Disciplina.NumeroCreditos;
                }
            }

            totalCreditos += turma.Disciplina.NumeroCreditos;

            if (totalCreditos > 25)
            {
                throw new ArgumentException("O aluno não pode ultrapassar 25 créditos");
            }
        }

        public void Adicionar(Turma turma)
        {
            if (turma == null)
            {
                throw new ArgumentNullException(nameof(turma), "Turma inválida");
            }

            ValidarTurma(turma.Nome);

            turmaRepository.Adicionar(turma);
        }

        public List<Turma> ListarTodos()
        {
            return turmaRepository.ListarTodos();
        }

        public Turma BuscarPorId(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("O ID da turma deve ser maior que zero");
            }

            Turma turma = turmaRepository.BuscarPorId(id);

            if (turma == null)
            {
                throw new ArgumentException("Turma não encontrada");
            }

            return turma;
        }

        public void Atualizar(Turma turma)
        {
            if (turma == null)
            {
                throw new ArgumentNullException(nameof(turma), "Turma inválida");
            }

            if (turma.Id <= 0)
            {
                throw new ArgumentException("O ID da turma deve ser maior que zero");
            }

            ValidarTurma(turma.Nome);

            BuscarPorId(turma.Id);

            turmaRepository.Atualizar(turma);
        }

        public void Excluir(int id)
        {
            Turma turma = BuscarPorId(id);

            if (turma.Aberta)
            {
                throw new InvalidOperationException("Não é possível excluir uma turma aberta");
            }

            turmaRepository.Excluir(id);
        }

        public void MatricularAluno(Turma turma, Aluno aluno)
        {
            ValidarMatricula(turma, aluno);

            aluno.Turmas.Add(turma);
            turma.MatricularAluno(aluno);

            turmaRepository.Atualizar(turma);
        }

        public void AbrirTurma(Turma turma)
        {
            if (turma == null)
            {
                throw new ArgumentNullException(nameof(turma), "Turma inválida");
            }

            if (turma.Alunos.Count < 10)
            {
                throw new InvalidOperationException("A turma precisa ter pelo menos 10 alunos para ser aberta");
            }

            if (turma.Professor == null)
            {
                throw new InvalidOperationException("É necessário alocar um professor para abrir a turma");
            }

            if (turma.Professor.Excluido)
            {
                throw new InvalidOperationException("O professor está excluído");
            }

            if (turma.Professor.Afastado)
            {
                throw new InvalidOperationException("Não é possível abrir uma turma com professor afastado");
            }

            if (turma.Disciplina == null)
            {
                throw new InvalidOperationException("É necessário alocar uma disciplina para abrir a turma");
            }

            if (turma.Disciplina.Excluido)
            {
                throw new InvalidOperationException("A disciplina está excluída");
            }

            turma.Aberta = true;

            turmaRepository.Atualizar(turma);
        }

        public void AlocarProfessor(Turma turma, Professor professor)
        {
            if (turma == null || professor == null)
            {
                throw new ArgumentException("Turma ou professor inválido");
            }

            if (professor.Excluido)
            {
                throw new InvalidOperationException("Não é possível alocar um professor excluído");
            }

            if (professor.Afastado)
            {
                throw new InvalidOperationException("Não é possível alocar um professor afastado");
            }

            if (turma.Aberta)
            {
                throw new InvalidOperationException("Não é possível alterar uma turma aberta");
            }

            turma.Professor = professor;

            turmaRepository.Atualizar(turma);
        }

        public void AlocarDisciplina(Turma turma, Disciplina disciplina)
        {
            if (turma == null || disciplina == null)
            {
                throw new ArgumentException("Turma ou disciplina inválida");
            }

            if (disciplina.Excluido)
            {
                throw new InvalidOperationException("Não é possível alocar uma disciplina excluída");
            }

            if (turma.Aberta)
            {
                throw new InvalidOperationException("Não é possível alterar uma turma aberta");
            }

            turma.Disciplina = disciplina;

            turmaRepository.Atualizar(turma);
        }

        public void CancelarMatricula(Turma turma, Aluno aluno)
        {
            if (turma == null)
            {
                throw new ArgumentNullException(nameof(turma), "Turma inválida");
            }

            if (aluno == null)
            {
                throw new ArgumentNullException(nameof(aluno), "Aluno inválido");
            }

            if (!turma.Alunos.Exists(a => a.Id == aluno.Id))
            {
                throw new ArgumentException("O aluno não está matriculado nesta turma");
            }

            turma.Alunos.RemoveAll(a => a.Id == aluno.Id);
            aluno.Turmas.RemoveAll(t => t.Id == turma.Id);

            turmaRepository.Atualizar(turma);
        }
    }
}
