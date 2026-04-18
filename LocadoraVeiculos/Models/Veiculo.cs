using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LocadoraVeiculos.Models
{
    public class Veiculo
    {
        [Key]
        public int Id {  get; set; }
        [Required]
        public string ? Modelo { get; set; }
        [Required]
        public int AnoFabricacao { get; set; }
        [Required]
        public double Quilometragem { get; set; }
        [Required]
        public int FabricanteId { get; set; }
        [ForeignKey("FabricanteId")]
        public Fabricante Fabricante {  get; set; }
        [Required]
        public int CategoriaId {  get; set; }
        [ForeignKey("CategoriaId")]
        public Categoria Categoria { get; set; }


    }
}
