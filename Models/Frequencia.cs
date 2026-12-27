namespace SistemaControleAcademicoTp5.Models
{
    public class Frequencia
    {
        public int Id { get; set; }

        public double? Percentual { get; set; }

        public Aluno Aluno { get; set; }
        public Turma Turma { get; set; }
    }
}