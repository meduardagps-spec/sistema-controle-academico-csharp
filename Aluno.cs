using System;
using System.Collections.Generic;

namespace SistemaControleAcademicoTp5.Models
{
    public class Aluno : Usuario
    {
        public List<Turma> Turmas { get; set; }
        public List<Disciplina> DisciplinasConcluidas { get; set; }

        public List<Notas> Notas { get; set; }
        public List<Frequencia> Frequencias { get; set; }

        public Aluno(int id, string nome) : base(id, nome)
        {
            Turmas = new List<Turma>();
            DisciplinasConcluidas = new List<Disciplina>();
            Notas = new List<Notas>();
            Frequencias = new List<Frequencia>();
        }

        public override string ToString()
        {
            return "Aluno " + base.ToString();
        }
    }
}