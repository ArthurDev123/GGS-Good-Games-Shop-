using ApplicationCore.Domain.EN;
using GGS.Models;

namespace GGS.Assemblers
{
    public class VendedorAssembler
    {
        public VendedorViewModel ConvertirENToViewModel(Vendedor en)
        {
            VendedorViewModel viewModel = new()
            {
                Id = en.Id,
                NombreUsuario = en.NombreUsuario,
                Correo = en.Correo,
                Telefono = en.Telefono,
                Apodo = en.Apodo,
                Contraseña = en.Contraseña
            };
            return viewModel;
        }
        public IList<VendedorViewModel> ConvertirListENToViewModel(IList<Vendedor> ens)
        {
            IList<VendedorViewModel> vendedores = new List<VendedorViewModel>();
            foreach (Vendedor en in ens)
            {
                vendedores.Add(ConvertirENToViewModel(en));
            }
            return vendedores;
        }
    }
}
