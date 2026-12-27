using System;
using System.Collections.Generic;

namespace SistemaControleAcademicoTp5.Models
{
    public class Curso
    {
        public int Id { get; set; }
        public string Nome { get; set; }

        public List<Disciplina> Disciplinas { get; set; }

        public Curso(int id, string nome)
        {
            Id = id;
            Nome = nome;

            Disciplinas = new List<Disciplina>();
        }

        public override string ToString()
        {
            return $"Curso ID: {Id} | Nome: {Nome}";
        }
    }
}
