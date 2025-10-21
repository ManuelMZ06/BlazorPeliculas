using System.ComponentModel.DataAnnotations;
namespace PeliculasBlazorApp.Models
{
    public class Pelicula
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required(ErrorMessage = "El titulo es obligatorio.")]
        [StringLength(200, ErrorMessage = "maximo 200 caracteres.")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El género es obligatorio.")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
        public string Genero { get; set; } = string.Empty;

        [Range(1900, 2100, ErrorMessage = "El año debe estar entre 1900 y 2100.")]
        public int Anio { get; set; } = DateTime.Now.Year;

        [Range(0, 10, ErrorMessage = "La calificación debe estar entre 0 y 10.")]
        public double Calificacion { get; set; }

        public bool EsFavorita { get; set; }
    }
}
