using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GGS.Models
{
    public class VideojuegoViewModel
    {
        [ScaffoldColumn(false)]
        public long Id { get; set; }

        [Display(Prompt = "Indica el nombre del videojuego", Description = "Nombre del videojuego", Name = "Nombre")]
        [Required(ErrorMessage = "Debe indicar un nombre para el videojuego")]
        [StringLength(maximumLength: 100, ErrorMessage = "El nombre no puede tener más de 100 caracteres")]
        public string Name { get; set; }

        [Display(Prompt = "Indica el precio del videojuego", Description = "Precio del videojuego", Name = "Precio")]
        [Required(ErrorMessage = "Debe indicar un precio para el videojuego")]
        [Range(0.01, 1000.00, ErrorMessage = "El precio debe estar entre 0.01 y 1000.00")]
        public float Precio { get; set; }

        [Display(Prompt = "Selecciona la categoría del videojuego", Description = "Categoría del videojuego", Name = "Categoría")]
        [Required(ErrorMessage = "Debe seleccionar una categoría para el videojuego")]
        public long CategoriaId { get; set; }

        [Display(Prompt = "Selecciona una imagen para el videojuego", Description = "Imagen del videojuego", Name = "Imagen")]
        public IFormFile? ImagenArchivo { get; set; }

        // Propiedad para almacenar la imagen en base64 para mostrarla
        public string? ImagenBase64 { get; set; }

        // Propiedad para mostrar el nombre de la categoría
        public string CategoriaNombre { get; set; } = string.Empty;

        // Lista de categorías disponibles para el dropdown usando SelectListItem
        public IList<SelectListItem> CategoriasDisponibles { get; set; } = new List<SelectListItem>();
    }
}