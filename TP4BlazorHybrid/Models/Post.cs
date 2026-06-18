using System.ComponentModel.DataAnnotations;

namespace TP4BlazorHybrid.Models
{
    // Modelo que representa una publicación de JSONPlaceholder.
    public class Post
    {
        // ID del usuario dueño de la publicación.
        [Required(ErrorMessage = "El UserId es obligatorio.")]
        [Range(1, 500, ErrorMessage = "El UserId debe ser mayor a 0.")]
        public int UserId { get; set; }

        // ID de la publicación.
        // Este valor normalmente lo genera la API.
        public int Id { get; set; }

        // Título de la publicación.
        [Required(ErrorMessage = "El título es obligatorio.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El título debe tener entre 3 y 100 caracteres.")]
        public string Title { get; set; } = string.Empty;

        // Contenido de la publicación.
        [Required(ErrorMessage = "El contenido es obligatorio.")]
        [StringLength(500, MinimumLength = 5, ErrorMessage = "El contenido debe tener entre 5 y 500 caracteres.")]
        public string Body { get; set; } = string.Empty;
    }
}