using System.ComponentModel.DataAnnotations;

namespace LocadoraVeiculos.Models
{
    public class Categoria
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string? Name { get; set; }
        [Required]
        public string? Descricao { get; set; }
    }
}
