using ApplicationCore.Domain.EN;
using ApplicationCore.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;


namespace GGS.Models
{
    public class SoporteViewModel
    {
        [ScaffoldColumn(false)]

        public int Id { get; set; }
        [Display(Prompt = "Indica el nombre del soporte", Description = "Nombre del soporte", Name = "Nombre")]
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(maximumLength: 100, ErrorMessage = "El nombre no puede tener más de 100 caracteres")]
        public required string Nombre { get; set; }

        [Display(Prompt = "Indica la descripción del soporte", Description = "Descripción del soporte", Name = "Descripción")]
        [Required(ErrorMessage = "La descripción es obligatoria")]
        [StringLength(maximumLength: 500, ErrorMessage = "La descripción no puede tener más de 500 caracteres")]
        public required string Descripcion { get; set; }
        [Display(Prompt = "Indica el estado del soporte", Description = "Estado del soporte", Name = "Estado")]
        [Required(ErrorMessage = "El estado es obligatorio")]
        public string Estado { get; set; } = string.Empty;

        // Nombre del usuario que creó la solicitud (para visualización admin)
        public string? UsuarioNombre { get; set; }

    }
}

