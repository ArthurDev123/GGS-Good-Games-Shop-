using ApplicationCore.Domain.EN;
using GGS.Models;
using System.Collections.Generic;

namespace GGS.Assemblers
{
    public class PedidoAssembler
    {
        public PedidoViewModel ConvertirENToViewModel(Pedido en)
        {
            PedidoViewModel ped = new PedidoViewModel();
            ped.Id = en.Id;
            ped.Total = en.Total;
            ped.UsuarioId = en.Usuario?.Id;
            ped.NombreUsuario = en.Usuario?.NombreUsuario ?? string.Empty;
            ped.CantidadVideojuegos = en.Videojuegos?.Count ?? 0;

            // Convertir videojuegos si existen
            if (en.Videojuegos != null)
            {
                foreach (var videojuego in en.Videojuegos)
                {
                    ped.Videojuegos.Add(new VideojuegoInfoViewModel
                    {
                        Id = videojuego.Id,
                        Name = videojuego.Name,
                        Precio = videojuego.Precio
                    });
                }
            }

            // Convertir transaccion si existe
            if (en.Transaccion != null)
            {
                ped.Transaccion = new TransaccionInfoViewModel
                {
                    Id = en.Transaccion.Id,
                    Estado = en.Transaccion.TipoOperacion.ToString(),
                    Fecha = en.Transaccion.Fecha
                };
            }

            return ped;
        }

        public IList<PedidoViewModel> ConvertirListENToViewModel(IList<Pedido> ens)
        {
            IList<PedidoViewModel> pedidos = new List<PedidoViewModel>();
            foreach (Pedido en in ens)
            {
                pedidos.Add(ConvertirENToViewModel(en));
            }
            return pedidos;
        }
    }
}