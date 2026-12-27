namespace SistemaControleAcademicoTp5.Models
{
    public class Notas
    {
        public int Id { get; set; }

        public double? NotaP1 { get; set; }
        public double? NotaP2 { get; set; }
        public double? NotaP3 { get; set; }

        public double? Media { get; set; }
        public string Situacao { get; set; }

        public Aluno Aluno { get; set; }
        public Turma Turma { get; set; }

        public Notas()
        {
            Situacao = "Em andamento";
        }
    }
}
