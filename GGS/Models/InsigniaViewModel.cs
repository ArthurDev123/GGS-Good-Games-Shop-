using ApplicationCore.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;


namespace GGS.Models
{
    public class InsigniaViewModel
    {
        [ScaffoldColumn(false)]
        public long Id { get; set; }

        [Display(Prompt = "Indica el tipo de insignia del Usuario", Description = "Perfil de la insignia del usuario", Name = "Tipo de Insignia")]
        [Required(ErrorMessage = "Debe indicar un tipo de insignia para la insignia")]
        public TipoInsignia Perfil { get; set; }


        [Display(Prompt = "Indica la ruta de la imagen", Description = "Ruta de la Imagen", Name = "Ruta de la Imagen")]
        [Required(ErrorMessage = "Debe indicar una ruta para la imagen.")]
        [StringLength(maximumLength: 200, ErrorMessage = "La ruta de la imagen no puede tener mas de 200 caracteres")]
        public string RutaDelImg { get; set; }

    }
}
