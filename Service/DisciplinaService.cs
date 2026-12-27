
using SistemaControleAcademicoTp5.Models;
using SistemaControleAcademicoTp5.Repository;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaControleAcademicoTp5.Service
{
    public class DisciplinaService
    {
        private readonly DisciplinaRepository disciplinaRepository;
        private readonly TurmaRepository turmaRepository;

        public DisciplinaService(DisciplinaRepository disciplinaRepository,
                                 TurmaRepository turmaRepository)
        {
            this.disciplinaRepository = disciplinaRepository;
            this.turmaRepository = turmaRepository;
        }

        private void ValidarDisciplina(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
            {
                throw new ArgumentException("O nome da disciplina não pode ser vazio");
            }

            if (nome.Trim().Length < 2)
            {
                throw new ArgumentException("O nome da disciplina deve ter pelo menos dois caracteres");
            }
        }

        public void Adicionar(Disciplina disciplina)
        {
            if (disciplina == null)
            {
                throw new ArgumentNullException(nameof(disciplina), "Disciplina inválida");
            }

            ValidarDisciplina(disciplina.Nome);

            disciplinaRepository.Adicionar(disciplina);
        }

        public List<Disciplina> ListarTodos()
        {
            return disciplinaRepository.ListarTodos();
        }

        public Disciplina BuscarPorId(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("O ID da disciplina deve ser maior que zero");
            }

            Disciplina disciplina = disciplinaRepository.BuscarPorId(id);

            if (disciplina == null)
            {
                throw new ArgumentException("Disciplina não encontrada");
            }

            return disciplina;
        }

        public void Atualizar(Disciplina disciplina)
        {
            if (disciplina == null)
            {
                throw new ArgumentNullException(nameof(disciplina), "Disciplina inválida");
            }

            if (disciplina.Id <= 0)
            {
                throw new ArgumentException("O ID da disciplina deve ser maior que zero");
            }

            Disciplina existente = BuscarPorId(disciplina.Id);

            if (existente.Excluido)
            {
                throw new InvalidOperationException("Não é possível atualizar uma disciplina excluída");
            }

            ValidarDisciplina(disciplina.Nome);

            disciplinaRepository.Atualizar(disciplina);
        }

        public void Excluir(int id)
        {
            Disciplina disciplina = BuscarPorId(id);

            if (disciplina.Excluido)
            {
                throw new InvalidOperationException("A disciplina já está excluída");
            }

            disciplina.Excluido = true;

            disciplinaRepository.Atualizar(disciplina);
        }

        public List<Turma> ListarTurmasDaDisciplina(int idDisciplina)
        {
            Disciplina disciplina = BuscarPorId(idDisciplina);

            if (disciplina.Excluido)
            {
                throw new InvalidOperationException("Disciplina excluída não pode realizar consultas de turmas");
            }

            return turmaRepository.ListarTodos()
                .Where(t => t.Disciplina != null && t.Disciplina.Id == idDisciplina)
                .ToList();
        }
    }
}
