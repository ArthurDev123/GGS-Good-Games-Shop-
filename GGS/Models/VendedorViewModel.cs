using System.ComponentModel.DataAnnotations;

namespace GGS.Models
{
    public class VendedorViewModel
    {
        [ScaffoldColumn(false)]
        public long Id { get; set; }

        [Display(Prompt = "Indica el nombre de usuario", Description = "Nombre de usuario único", Name = "Nombre de Usuario")]
        [Required(ErrorMessage = "Debe indicar el nombre de usuario.")]
        [StringLength(maximumLength: 50, ErrorMessage = "El nombre de usuario no puede tener más de 50 caracteres")]
        public required string NombreUsuario { get; set; }

        [Display(Prompt = "Indica el correo electrónico", Description = "Correo electrónico válido", Name = "Correo Electrónico")]
        [Required(ErrorMessage = "Debe indicar el correo electrónico.")]
        [EmailAddress(ErrorMessage = "Debe ser un correo electrónico válido")]
        [StringLength(maximumLength: 100, ErrorMessage = "El correo no puede tener más de 100 caracteres")]
        public required string Correo { get; set; }

        [Display(Prompt = "Indica el número de teléfono", Description = "Número de teléfono", Name = "Teléfono")]
        [Phone(ErrorMessage = "Debe ser un número de teléfono válido")]
        [StringLength(maximumLength: 20, ErrorMessage = "El teléfono no puede tener más de 20 caracteres")]
        public string Telefono { get; set; } = string.Empty;

        [Display(Prompt = "Indica el apodo", Description = "Apodo o nombre público", Name = "Apodo")]
        [StringLength(maximumLength: 50, ErrorMessage = "El apodo no puede tener más de 50 caracteres")]
        public string Apodo { get; set; } = string.Empty;

        [Display(Prompt = "Indica la contraseña", Description = "Contraseña de acceso", Name = "Contraseña")]
        [Required(ErrorMessage = "Debe indicar la contraseña.")]
        [StringLength(maximumLength: 100, MinimumLength = 6, ErrorMessage = "La contraseña debe tener entre 6 y 100 caracteres")]
        [DataType(DataType.Password)]
        public required string Contraseña { get; set; }
    }
}
