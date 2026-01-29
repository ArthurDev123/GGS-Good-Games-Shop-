// GGS/ViewModels/PagoViewModel.cs
using System.ComponentModel.DataAnnotations;

namespace GGS.ViewModels
{
    public class PagoViewModel
    {
        [ScaffoldColumn(false)]
        public long Id { get; set; }

        [Display(Name = "ID del Pedido")]
        [Required(ErrorMessage = "El ID del pedido es requerido")]
        public long PedidoId { get; set; }

        [Display(Name = "Email del Usuario")]
        [Required(ErrorMessage = "El email es requerido")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        [StringLength(200, ErrorMessage = "El email no puede exceder 200 caracteres")]
        public string UserEmail { get; set; } = string.Empty;

        [Display(Name = "Total")]
        [DataType(DataType.Currency)]
        [Range(0.01, 10000, ErrorMessage = "El total debe estar entre 0.01 y 10000")]
        public decimal Total { get; set; }

        [Display(Name = "URL de Checkout")]
        [Url(ErrorMessage = "URL inválida")]
        public string? UrlCheckout { get; set; }

        [Display(Name = "ID de Sesión Stripe")]
        public string? StripeSessionId { get; set; }

        [Display(Name = "Estado")]
        public string Estado { get; set; } = "Pendiente";

        [Display(Name = "Fecha")]
        [DataType(DataType.DateTime)]
        public DateTime Fecha { get; set; } = DateTime.Now;
    }

    public class ConfirmarCompraViewModel
    {
        [Display(Name = "ID del Pedido")]
        [Required(ErrorMessage = "El ID del pedido es requerido")]
        public long PedidoId { get; set; }

        [Display(Name = "Email")]
        [Required(ErrorMessage = "El email es requerido")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        public string UserEmail { get; set; } = string.Empty;

        [Display(Name = "URL de Éxito (opcional)")]
        [Url(ErrorMessage = "URL inválida")]
        public string? SuccessUrl { get; set; }

        [Display(Name = "URL de Cancelación (opcional)")]
        [Url(ErrorMessage = "URL inválida")]
        public string? CancelUrl { get; set; }
    }

    public class VerificarPagoViewModel
    {
        [Display(Name = "ID de Sesión Stripe")]
        [Required(ErrorMessage = "El ID de sesión es requerido")]
        public string SessionId { get; set; } = string.Empty;

        [Display(Name = "ID del Pedido")]
        [Required(ErrorMessage = "El ID del pedido es requerido")]
        public long PedidoId { get; set; }
    }

    public class PagoResultadoViewModel
    {
        [Display(Name = "Estado del Pago")]
        public string Estado { get; set; } = string.Empty;

        [Display(Name = "Mensaje")]
        public string Mensaje { get; set; } = string.Empty;

        [Display(Name = "ID del Pedido")]
        public long PedidoId { get; set; }

        [Display(Name = "Total Pagado")]
        [DataType(DataType.Currency)]
        public decimal Total { get; set; }

        [Display(Name = "Fecha del Pago")]
        [DataType(DataType.DateTime)]
        public DateTime? FechaPago { get; set; }

        [Display(Name = "URL para Continuar")]
        [Url(ErrorMessage = "URL inválida")]
        public string? ContinuarUrl { get; set; }

        public bool Exitoso { get; set; }
    }

    public class CarritoCheckoutViewModel
    {
        [Display(Name = "Email")]
        [Required(ErrorMessage = "El email es requerido")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Nombre Completo")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        public string? Nombre { get; set; }

        [Display(Name = "Teléfono")]
        [Phone(ErrorMessage = "Teléfono inválido")]
        public string? Telefono { get; set; }

        [Display(Name = "Dirección (opcional)")]
        [StringLength(200, ErrorMessage = "La dirección no puede exceder 200 caracteres")]
        public string? Direccion { get; set; }

        [Display(Name = "Notas (opcional)")]
        [StringLength(500, ErrorMessage = "Las notas no pueden exceder 500 caracteres")]
        [DataType(DataType.MultilineText)]
        public string? Notas { get; set; }

        [Display(Name = "Guardar información para futuras compras")]
        public bool GuardarInformacion { get; set; }

        [Display(Name = "Acepto los términos y condiciones")]
        [Range(typeof(bool), "true", "true", ErrorMessage = "Debes aceptar los términos y condiciones")]
        public bool AceptarTerminos { get; set; }
    }

    public class TransaccionViewModel
    {
        [ScaffoldColumn(false)]
        public long Id { get; set; }

        [Display(Name = "Fecha")]
        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
        public DateTime Fecha { get; set; }

        [Display(Name = "Total")]
        [DataType(DataType.Currency)]
        public decimal Total { get; set; }

        [Display(Name = "Método de Pago")]
        public string MetodoPago { get; set; } = string.Empty;

        [Display(Name = "Estado Stripe")]
        public string EstadoStripe { get; set; } = string.Empty;

        [Display(Name = "Usuario")]
        public string UsuarioNombre { get; set; } = string.Empty;

        [Display(Name = "Email del Usuario")]
        public string UsuarioEmail { get; set; } = string.Empty;

        [Display(Name = "ID del Pedido")]
        public long? PedidoId { get; set; }

        [Display(Name = "ID de Sesión Stripe")]
        public string? StripeSessionId { get; set; }
    }
}