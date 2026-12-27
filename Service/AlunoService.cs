
using SistemaControleAcademicoTp5.Models;
using SistemaControleAcademicoTp5.Repository;
using System;
using System.Collections.Generic;

namespace SistemaControleAcademicoTp5.Service
{
    public class AlunoService
    {
        private readonly AlunoRepository alunoRepository;

        public AlunoService(AlunoRepository alunoRepository)
        {
            this.alunoRepository = alunoRepository;
        }

        private void ValidarAluno(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
            {
                throw new ArgumentException("O nome do aluno não pode ser vazio");
            }

            if (nome.Trim().Length < 2)
            {
                throw new ArgumentException("O nome do aluno deve ter pelo menos dois caracteres");
            }
        }

        public void Adicionar(Aluno aluno)
        {
            if (aluno == null)
            {
                throw new ArgumentNullException(nameof(aluno), "Aluno inválido");
            }

            ValidarAluno(aluno.Nome);

            alunoRepository.Adicionar(aluno);
        }

        public List<Aluno> ListarTodos()
        {
            return alunoRepository.ListarTodos();
        }

        public Aluno BuscarPorId(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("O ID do aluno deve ser maior que zero");
            }

            Aluno aluno = alunoRepository.BuscarPorId(id);

            if (aluno == null)
            {
                throw new ArgumentException("Aluno não encontrado");
            }

            return aluno;
        }

        public void Atualizar(Aluno aluno)
        {
            if (aluno == null)
            {
                throw new ArgumentNullException(nameof(aluno), "Aluno inválido");
            }

            if (aluno.Id <= 0)
            {
                throw new ArgumentException("O ID do aluno deve ser maior que zero");
            }

            Aluno existente = BuscarPorId(aluno.Id);

            if (existente.Excluido)
            {
                throw new InvalidOperationException("Não é possível atualizar um aluno excluído");
            }

            ValidarAluno(aluno.Nome);

            alunoRepository.Atualizar(aluno);
        }

        public void Excluir(int id)
        {
            Aluno aluno = BuscarPorId(id);

            if (aluno.Excluido)
            {
                throw new InvalidOperationException("O aluno já está excluído");
            }

            aluno.Excluido = true;

            alunoRepository.Atualizar(aluno);
        }

        public List<Turma> ListarTurmasDoAluno(int idAluno)
        {
            Aluno aluno = BuscarPorId(idAluno);

            if (aluno.Excluido)
            {
                throw new InvalidOperationException("Aluno excluído não pode realizar consultas de turmas");
            }

            return aluno.Turmas;
        }
    }
}
