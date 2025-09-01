using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Models
{
    public class Prestamo
    {
        public int PrestamoId { get; set; }  // 1
        [DataType(DataType.Date)] public DateTime FechaPrestamo { get; set; } // 2
        [DataType(DataType.Date)] public DateTime FechaDevolucion { get; set; } // 3
        public int LibroId { get; set; }  // 4
        public int UsuarioId { get; set; }  // 5

        // Navegación
        public Libro? Libro { get; set; }
        public Usuario? Usuario { get; set; }
    }
}
