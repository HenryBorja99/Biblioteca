using System.ComponentModel.DataAnnotations;
namespace Biblioteca.Models
{
    public class Autor
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100)]
        public string Nombre { get; set; } = "";


        [StringLength(60)]
        public string? Nacionalidad { get; set; } 

        public ICollection<Libro> Libros { get; set; } = new List<Libro>();
    }
}
