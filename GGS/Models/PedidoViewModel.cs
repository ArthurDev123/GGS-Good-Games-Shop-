using ApplicationCore.Domain.EN;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace GGS.Models
{
    public class PedidoViewModel
    {
        [ScaffoldColumn(false)]
        public long Id { get; set; }

        [Display(Prompt = "Indica el total del pedido", Description = "Total del Pedido", Name = "Total")]
        [Required(ErrorMessage = "Debe indicar un total para el pedido.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El total debe ser mayor que 0.")]
        [DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = false)]
        public decimal Total { get; set; }

        [Display(Prompt = "Selecciona el usuario", Description = "Usuario que realiza el pedido", Name = "Usuario")]
        public string NombreUsuario { get; set; } = string.Empty;

        [Display(Name = "ID Usuario")]
        public long? UsuarioId { get; set; }

        // Propiedad para mostrar la cantidad de videojuegos
        public int CantidadVideojuegos { get; set; }

 // Lista de videojuegos que pertenecen a este pedido
        public IList<VideojuegoInfoViewModel> Videojuegos { get; set; } = new List<VideojuegoInfoViewModel>();

     // Informaci�n de la transacci�n asociada
        public TransaccionInfoViewModel? Transaccion { get; set; }
    }

    // ViewModel auxiliar para mostrar informaci�n b�sica de transacciones
    public class TransaccionInfoViewModel
    {
 public long Id { get; set; }
        public string Estado { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
    }
}