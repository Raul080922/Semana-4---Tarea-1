using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Models
{
    public class Libro
    {
        public int LibroId { get; set; }  // 1
        [Required] public string Titulo { get; set; } = string.Empty; // 2
        [Required] public string ISBN { get; set; } = string.Empty; // 3
        public int AutorId { get; set; }  // 4
        public int CategoriaId { get; set; }  // 5

        // Navegación
        public Autor? Autor { get; set; }
        public Categoria? Categoria { get; set; }
        public ICollection<Prestamo> Prestamos { get; set; } = new List<Prestamo>();
    }
}
