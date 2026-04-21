using System.Reflection.Metadata;

namespace WEB_MEDICOS.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string SenhaHash { get; set; }
        public string Nome { get; set; }
        public bool Ativo { get; set; }
        public DateTime CriandoEm { get; set;  }

        //vai servir para criação do banco de dados no mysql
        //get; set; serve para a modificação no banco de dados

    }
}
