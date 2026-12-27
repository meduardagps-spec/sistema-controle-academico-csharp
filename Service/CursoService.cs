using SistemaControleAcademicoTp5.Models;
using SistemaControleAcademicoTp5.Repository;
using System;
using System.Collections.Generic;

namespace SistemaControleAcademicoTp5.Service
{
    public class CursoService
    {
        private readonly CursoRepository cursoRepository;

        public CursoService(CursoRepository cursoRepository)
        {
            this.cursoRepository = cursoRepository;
        }

        private void ValidarCurso(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
            {
                throw new ArgumentException("O nome do curso não pode ser vazio");
            }

            if (nome.Trim().Length < 2)
            {
                throw new ArgumentException("O nome do curso deve ter pelo menos dois caracteres");
            }
        }

        public void Adicionar(Curso curso)
        {
            if (curso == null)
            {
                throw new ArgumentNullException(nameof(curso), "Curso inválido");
            }

            ValidarCurso(curso.Nome);

            cursoRepository.Adicionar(curso);
        }

        public List<Curso> ListarTodos()
        {
            return cursoRepository.ListarTodos();
        }

        public Curso BuscarPorId(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("O ID do curso deve ser maior que zero");
            }

            Curso curso = cursoRepository.BuscarPorId(id);

            if (curso == null)
            {
                throw new ArgumentException("Curso não encontrado");
            }

            return curso;
        }

        public void Atualizar(Curso curso)
        {
            if (curso == null)
            {
                throw new ArgumentNullException(nameof(curso), "Curso inválido");
            }

            if (curso.Id <= 0)
            {
                throw new ArgumentException("O ID do curso deve ser maior que zero");
            }

            ValidarCurso(curso.Nome);

            BuscarPorId(curso.Id);

            cursoRepository.Atualizar(curso);
        }

        public void Excluir(int id)
        {
            BuscarPorId(id);

            cursoRepository.Excluir(id);
        }
    }
}
