using System.ComponentModel.DataAnnotations;

namespace EvaluacionGRestaurante.Models
{
    public class Orden
    {
        [Key]
        public long OrdenId { get; set; }

        public int? ClienteId { get; set; }
        public Cliente? Cliente { get; set; }

        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        [Required, StringLength(20)]
        public string Estado { get; set; } = "Abierta"; // Abierta | Pagada | Cancelada

        [StringLength(300)]
        public string? Notas { get; set; }

        public ICollection<OrdenItem> Items { get; set; } = new List<OrdenItem>();
    }
}
