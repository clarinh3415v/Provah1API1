using System.ComponentModel.DataAnnotations;

namespace Provah1API.Models
{
    public class Visita
    {
        [Required]
        public string RAAluno { get; set; }

        [Required]
        public DateTime DataVisita { get; set; } = DateTime.Now;

        [Required, Range(10, 99)]
        public int NumeroProjeto { get; set; }

        [Required, Range(0, 5)]
        public int Nota { get; set; }
    }
}
