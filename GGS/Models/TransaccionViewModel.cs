using System.ComponentModel.DataAnnotations;

namespace GGS.Models
{
    public class TransaccionViewModel
    {
        [ScaffoldColumn(false)]
        public long Id { get; set; }

        [Display(Prompt = "Indica el usuario comprador", Description = "Usuario que realiza la compra", Name = "Usuario Comprador")]
        [Required(ErrorMessage = "Debe indicar el usuario comprador.")]
        public int Usuario { get; set; }

        [Display(Prompt = "Indica el método de pago", Description = "Método de pago", Name = "Método de Pago")]
        [Required(ErrorMessage = "Debe indicar el método de pago.")]
        [StringLength(maximumLength: 100, ErrorMessage = "El método de pago no puede tener más de 100 caracteres")]
        public required string MetodoPago { get; set; }

        [Display(Prompt = "Indica el monto de la transacción", Description = "Monto de la transacción", Name = "Monto")]
        [Required(ErrorMessage = "Debe indicar el monto de la transacción.")]
        [Range(0, float.MaxValue, ErrorMessage = "El monto debe ser mayor que 0")]
        public float Total { get; set; }

        [Display(Prompt = "Indica la fecha", Description = "Fecha de la transacción", Name = "Fecha")]
        [Required(ErrorMessage = "Debe indicar la fecha.")]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Display(Prompt = "Indica el tipo de operación", Description = "Tipo de operación", Name = "Tipo de Operación")]
        [Required(ErrorMessage = "Debe indicar el tipo de operación.")]
        public string TipoOperacion { get; set; } = string.Empty;
    }
}