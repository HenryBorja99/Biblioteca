using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Models
{
    public class Libro
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El título es obligatorio.")]
        [StringLength(150, ErrorMessage = "El título no puede ser mayor a 150 caracteres.")]
        [Display(Name = "Título")]
        public string Titulo { get; set; } = "";
        /*
        [Required(ErrorMessage = "El autor es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre del autor no puede ser mayor a 100 caracteres.")]
        public string Autor { get; set; } = "";

        */
        [Display(Name = "Autor")]
        public int AutorId { get; set; }
        public Autor Autor { get; set; } = null!;

        [Range(1410, 2200, ErrorMessage = "El año de publicación debe estar entre 1410 y 2200.")]
        [Display(Name = "Año de Publicación")]
        public int AnioPublicacion { get; set; }

        
    }
}
