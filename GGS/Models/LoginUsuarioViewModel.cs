using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
namespace GGS.Models
{
    public class LoginUsuarioViewModel
    {
        [Display(Prompt = "Introduce el Nombre del Usuario", Description = "Nombre de Usuario", Name = "NombreUsuario")]
        [Required(ErrorMessage = "El nombre del usuario es obligatorio.")]
        public string NombreUsuario { get; set; }
        [Display(Prompt = "Introduce el Password del Usuario", Description = "Password Usuario", Name = "Contraseña")]
        [Required(ErrorMessage = "El password del usuario es obligatorio.")]
        [DataType(DataType.Password)]
        public string Contraseña { get; set; }
    }

}
