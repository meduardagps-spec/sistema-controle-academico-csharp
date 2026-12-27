

using SistemaControleAcademicoTp5.Models;
using SistemaControleAcademicoTp5.Repository;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaControleAcademicoTp5.Service
{
    public class ProfessorService
    {
        private readonly ProfessorRepository professorRepository;
        private readonly TurmaRepository turmaRepository;

        public ProfessorService(ProfessorRepository professorRepository,
                                TurmaRepository turmaRepository)
        {
            this.professorRepository = professorRepository;
            this.turmaRepository = turmaRepository;
        }

        private void ValidarProfessor(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
            {
                throw new ArgumentException("O nome do professor não pode ser vazio");
            }

            if (nome.Trim().Length < 2)
            {
                throw new ArgumentException("O nome do professor deve ter pelo menos dois caracteres");
            }
        }

        public void Adicionar(Professor professor)
        {
            if (professor == null)
            {
                throw new ArgumentNullException(nameof(professor), "Professor inválido");
            }

            ValidarProfessor(professor.Nome);

            professorRepository.Adicionar(professor);
        }

        public List<Professor> ListarTodos()
        {
            return professorRepository.ListarTodos();
        }

        public Professor BuscarPorId(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("O ID do professor deve ser maior que zero");
            }

            Professor professor = professorRepository.BuscarPorId(id);

            if (professor == null)
            {
                throw new ArgumentException("Professor não encontrado");
            }

            return professor;
        }

        public void Atualizar(Professor professor)
        {
            if (professor == null)
            {
                throw new ArgumentNullException(nameof(professor), "Professor inválido");
            }

            if (professor.Id <= 0)
            {
                throw new ArgumentException("O ID do professor deve ser maior que zero");
            }

            Professor existente = BuscarPorId(professor.Id);

            if (existente.Excluido)
            {
                throw new InvalidOperationException("Não é possível atualizar um professor excluído");
            }

            ValidarProfessor(professor.Nome);

            professorRepository.Atualizar(professor);
        }

        public void Excluir(int id)
        {
            Professor professor = BuscarPorId(id);

            if (professor.Excluido)
            {
                throw new InvalidOperationException("O professor já está excluído");
            }

            professor.Excluido = true;

            professorRepository.Atualizar(professor);
        }

        public List<Turma> ListarTurmasDoProfessor(int idProfessor)
        {
            Professor professor = BuscarPorId(idProfessor);

            if (professor.Excluido)
            {
                throw new InvalidOperationException("Professor excluído não pode realizar consultas de turmas");
            }

            return turmaRepository.ListarTodos()
                .Where(t => t.Professor != null && t.Professor.Id == idProfessor)
                .ToList();
        }
    }
}
