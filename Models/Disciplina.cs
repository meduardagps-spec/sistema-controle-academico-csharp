using System;
using System.Collections.Generic;

namespace SistemaControleAcademicoTp5.Models
{
    public class Disciplina
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string Nome { get; set; }
        public int CargaHoraria { get; set; }
        public int NumeroCreditos { get; set; }
        public string Descricao { get; set; }
        public bool Excluido { get; set; }

        public List<Disciplina> PreRequisitos { get; set; }

        public Disciplina(int id, string codigo, string nome,
                          int cargaHoraria, int numeroCreditos, 
                          string descricao)
        {
            Id = id;
            Codigo = codigo;
            Nome = nome;
            CargaHoraria = cargaHoraria;
            NumeroCreditos = numeroCreditos;
            Descricao = descricao;

            PreRequisitos = new List<Disciplina>();
        }

        public override string ToString()
        {
            return $"Disciplina ID: {Id} | Código: {Codigo} | Nome: {Nome}";
        }
    }
}
