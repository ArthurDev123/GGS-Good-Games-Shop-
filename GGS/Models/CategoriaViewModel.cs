using ApplicationCore.Domain.EN;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GGS.Models
{
    public class CategoriaViewModel
    {
        [ScaffoldColumn(false)]
        public long Id { get; set; }

        [Display(Prompt = "Indica el nombre de la categoría", Description = "Nombre de la categoría", Name = "Nombre")]
        [Required(ErrorMessage = "Debe indicar un nombre para la categoría")]
        [StringLength(maximumLength: 100, ErrorMessage = "El nombre no puede tener más de 100 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [Display(Prompt = "Indica la descripción de la categoría", Description = "Descripción de la categoría", Name = "Descripción")]
        [Required(ErrorMessage = "Debe indicar una descripción para la categoría")]
        [StringLength(maximumLength: 500, ErrorMessage = "La descripción no puede tener más de 500 caracteres")]
        public string Descripcion { get; set; } = string.Empty;

        // Propiedad para mostrar la cantidad de videojuegos
        public int CantidadVideojuegos { get; set; }

        // Lista de videojuegos que pertenecen a esta categoría
        public IList<VideojuegoInfoViewModel> Videojuegos { get; set; } = new List<VideojuegoInfoViewModel>();
    }

    // ViewModel auxiliar para mostrar información básica de videojuegos
    public class VideojuegoInfoViewModel
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public float Precio { get; set; }
    }
}