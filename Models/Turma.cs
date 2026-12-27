using System.Collections.Generic;

namespace SistemaControleAcademicoTp5.Models
{
    public class Turma
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Periodo { get; set; }
        public string Horario { get; set; }
        public string Local { get; set; }
        public Professor Professor { get; set; }
        public Disciplina Disciplina { get; set; }
        public bool Aberta { get; set; }

        public List<Aluno> Alunos { get; set; }
        public List<Notas> Notas { get; set; }
        public List<Frequencia> Frequencias { get; set; }

        public Turma()
        {
            Alunos = new List<Aluno>();
            Notas = new List<Notas>();
            Frequencias = new List<Frequencia>();
        }

        public Turma(int id, string nome, string periodo,
                     string horario, string local,
                     Professor professor, Disciplina disciplina) : this()
        {
            Id = id;
            Nome = nome;
            Periodo = periodo;
            Horario = horario;
            Local = local;
            Professor = professor;
            Disciplina = disciplina;
            Aberta = false;
        }

        public override string ToString()
        {
            return $"Turma ID: {Id} | Nome: {Nome}";
        }

        public void MatricularAluno(Aluno aluno)
        {
            if (aluno != null && !Alunos.Contains(aluno))
            {
                Alunos.Add(aluno);
            }
        }
    }
}