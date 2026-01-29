using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace GGS.Models
{
    public class UsuarioViewModel
    {
        [ScaffoldColumn(false)]
        public long Id { get; set; }
        [Display(Prompt = "Indica el Nombre de Usuario", Description = "Nombre de Usuario", Name = "Nombre de Usuario")]
        [Required(ErrorMessage = "Debe indicar un nombre para el Usuario")]
        [StringLength(maximumLength: 100, ErrorMessage = "El nombre de usuario no puede tener mas de 100 caracteres")]
        public string NombreUsuario { get; set; } = string.Empty;

        [Display(Prompt = "Indica el Correo Electrónico del Usuario", Description = "Correo Electrónico del Usuario", Name ="Correo Electrónico")]
        [Required(ErrorMessage = "Debe indicar un correo para el Usuario")]
        [EmailAddress(ErrorMessage = "El formato del correo electrónico no es válido")]
        [StringLength(maximumLength:200, ErrorMessage ="El correo electronico no puede tener mas de 200 caracteres")]
        public string Correo { get; set; } = string.Empty;

        [Display(Prompt = "Indica el telefono del Usuario", Description ="Telefono Movil del Usuario", Name ="Telefono Movil")]
        [Required(ErrorMessage = "Debe indicar un Telefono para el Usuario")]
        [StringLength(maximumLength: 9, ErrorMessage = "El Telefono Movil no puede tener mas de 9 caracteres")]
        public string Telefono { get; set; } = string.Empty;


        [Display(Prompt = "Indica el Apodo del Usuario", Description = "Apodo del Usuario", Name = "Apodo")]
        [Required(ErrorMessage = "Debe indicar un Apodo para el Usuario")]
        [StringLength(maximumLength: 100, ErrorMessage = "El apodo no puede tener mas de 100 caracteres")]
        public string Apodo { get; set; } = string.Empty;

        [Display(Prompt = "Indica la Contraseña del Usuario",Description = "Contraseña del Usuario",Name = "Contraseña")]
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Debe indicar una contraseña para el Usuario")]
        [StringLength(15, MinimumLength = 1, ErrorMessage = "La contraseña no puede tener menos de 1 caracter y más de 15 caracteres")]
        public string Contraseña { get; set; } = string.Empty;

        [Display(Name = "Foto de Perfil")]
        public byte[]? Foto { get; set; }

    }

}
