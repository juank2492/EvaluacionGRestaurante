using System.ComponentModel.DataAnnotations;

namespace EvaluacionGRestaurante.Models
{
    public class Cliente
    {
        [Key]
        public int ClienteId { get; set; }

        [Required, StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Apellido { get; set; } = string.Empty;

        [StringLength(255)]
        [EmailAddress]
        public string? Email { get; set; }

        [StringLength(50)]
        public string? Telefono { get; set; }

        public ICollection<Orden>? Ordenes { get; set; }
    }
}
