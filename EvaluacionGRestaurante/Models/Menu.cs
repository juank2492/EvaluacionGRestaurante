using System.ComponentModel.DataAnnotations;

namespace EvaluacionGRestaurante.Models
{
    public class Menu
    {
        [Key]
        public int MenuId { get; set; }

        [Required, StringLength(120)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Descripcion { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Precio { get; set; }

        public bool Disponible { get; set; } = true;
    }
}
