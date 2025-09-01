using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Models
{
    public class Categoria
    {
        public int CategoriaId { get; set; }  // 1
        [Required] public string Nombre { get; set; } = string.Empty;  // 2
        [Required] public string Descripcion { get; set; } = string.Empty; // 3
        [Required] public string Area { get; set; } = string.Empty; // 4
        [Required] public string Codigo { get; set; } = string.Empty; // 5

        // Navegación
        public ICollection<Libro> Libros { get; set; } = new List<Libro>();
    }
}
