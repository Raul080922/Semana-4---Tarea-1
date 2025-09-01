using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Models
{
    public class Usuario
    {
        public int UsuarioId { get; set; }  // 1
        [Required] public string Nombre { get; set; } = string.Empty; // 2
        [Required] public string Apellido { get; set; } = string.Empty; // 3
        [Required, EmailAddress] public string Email { get; set; } = string.Empty; // 4
        [Required] public string Telefono { get; set; } = string.Empty; // 5

        // Navegación
        public ICollection<Prestamo> Prestamos { get; set; } = new List<Prestamo>();
    }
}
