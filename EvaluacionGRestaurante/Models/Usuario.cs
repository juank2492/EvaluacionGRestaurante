using System.ComponentModel.DataAnnotations;

namespace EvaluacionGRestaurante.Models
{
    public class Usuario
    {
        [Key]
        public int UsuarioId { get; set; }

        [Required, StringLength(100)]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required, StringLength(30)]
        public string Rol { get; set; } = "Caja"; // Admin, Caja

        public ICollection<Orden>? Ordenes { get; set; }
    }
}
