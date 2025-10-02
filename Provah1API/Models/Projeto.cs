using System.ComponentModel.DataAnnotations;

namespace Provah1API.Models
{
    public class Projeto
    {
        [Required, MinLength(3), MaxLength(50)]
        public string NomeProjeto { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, Range(1, 8)]
        public int Turma { get; set; }

        [Required, MaxLength(500)]
        public string Descricao { get; set; }

        [Required, Range(10, 99)]
        public int NumeroProjeto { get; set; }
    }
}
