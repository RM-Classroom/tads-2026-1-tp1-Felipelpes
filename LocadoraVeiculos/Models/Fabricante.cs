using System.ComponentModel.DataAnnotations;

namespace LocadoraVeiculos.Models
{
    public class Fabricante
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string? Nome { get; set; }
    }
}
