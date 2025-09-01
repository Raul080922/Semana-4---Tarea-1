using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Models
{
    public class Autor
    {
        public int AutorId { get; set; }  // 1
        [Required] public string Nombre { get; set; } = string.Empty;  // 2
        [Required] public string Apellido { get; set; } = string.Empty; // 3
        [DataType(DataType.Date)] public DateTime FechaNacimiento { get; set; } // 4
        [Required] public string Nacionalidad { get; set; } = string.Empty; // 5

        // Navegación
        public ICollection<Libro> Libros { get; set; } = new List<Libro>();
    }
}
