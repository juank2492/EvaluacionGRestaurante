using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace EvaluacionGRestaurante.Models
{
    public class OrdenItem
    {
        [Key]
        public long OrdenItemId { get; set; }

        public long OrdenId { get; set; }
        public Orden? Orden { get; set; }

        public int MenuId { get; set; }
        public Menu? Menu { get; set; }

        [Required, StringLength(120)]
        public string NombreMenu { get; set; } = string.Empty;

        [Precision(10, 2)]
        public decimal PrecioUnit { get; set; }

        [Range(1, int.MaxValue)]
        public int Cantidad { get; set; }
    }
}
