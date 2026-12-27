using System;
using System.Collections.Generic;

namespace SistemaControleAcademicoTp5.Models
{
    public class Professor : Usuario
    {
        public string Matricula { get; set; }
        public string Endereco { get; set; }
        public string Telefone { get; set; }
        public string Titulacao { get; set; }
        public string FormaContratacao { get; set; }
        public string CurriculoResumido { get; set; }
        public string DisponibilidadeHorario { get; set; }
        public List<Disciplina> Disciplinas { get; set; }
        public bool Afastado { get; set; }


        public Professor(int id, string nome, string matricula,
                         string endereco, string telefone,
                         string titulacao, string formaContratacao,
                         string curriculoResumido, string disponibilidadeHorario)
            : base(id, nome)
        {

            Matricula = matricula;
            Endereco = endereco;
            Telefone = telefone;
            Titulacao = titulacao;
            FormaContratacao = formaContratacao;
            CurriculoResumido = curriculoResumido;
            DisponibilidadeHorario = disponibilidadeHorario;

            Disciplinas = new List<Disciplina>();
            Afastado = false;
        }

        public override string ToString()
        {
            return $"Professor " + base.ToString() + $" | {Matricula}";
        }

        public void Afastar()
        {
            Afastado = true;
        }

        public void Reativar()
        {
            Afastado = false;
        }
    }
}

