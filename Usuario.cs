
namespace SistemaControleAcademicoTp5.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public bool Excluido { get; set; }

        public Usuario(int id, string nome)
        {
            Id = id;
            Nome = nome;
            Excluido = false;
        }

        public override string ToString()
        {
            return $"ID:{Id} | Nome: {Nome} | Excluído: {Excluido}";
        }
    }
}
