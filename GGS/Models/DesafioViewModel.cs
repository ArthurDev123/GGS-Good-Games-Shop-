using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace GGS.Models
{
    public class DesafioViewModel
    {
        [ScaffoldColumn(false)]
        public long Id { get; set; }

        [Display(Prompt = "Indica el nombre del Desafio", Description = "Nombre del Desafio", Name = "Nombre")]
        [Required(ErrorMessage = "Debe indicar un nombre al desafio.")]
        [StringLength(maximumLength: 50, ErrorMessage = "El nombre del desafio no puede tener mas de 50 caracteres.")]
        public string Nombre { get; set; }

        [Display(Prompt = "Indica la descripción del desafio", Description = "Descripcion del Desafio", Name = "Descripción")]
        [Required(ErrorMessage = "Debe indicar una descripción al desafio.")]
        [StringLength(maximumLength: 200, ErrorMessage = "La descripción no puede tener mas de 200 caracteres")]
        public string Descripcion { get; set; }

    }
}
