using ApplicationCore.Domain.EN;
using GGS.Models;

namespace GGS.Assemblers
{
    public class TransaccionAssembler
    {
        public TransaccionViewModel ConvertirENToViewModel(Transaccion en)
        {
            TransaccionViewModel viewModel = new()
            {
                Id = en.Id,
                Total = (float)en.Total,
                MetodoPago = en.MetodoPago,
                Fecha = en.Fecha,
                TipoOperacion = en.TipoOperacion.ToString(),
                Usuario = (int)en.Usuario.Id
            };
            return viewModel;
        }

        public IList<TransaccionViewModel> ConvertirListENToViewModel(IList<Transaccion> ens)
        {
            IList<TransaccionViewModel> transacciones = new List<TransaccionViewModel>();
            foreach (Transaccion en in ens)
            {
                transacciones.Add(ConvertirENToViewModel(en));
            }
            return transacciones;
        }
    }
}
