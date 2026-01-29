using ApplicationCore.Domain.EN;
using GGS.Models;

namespace GGS.Assemblers
{
    public class DesafioAssembler
    {
        public DesafioViewModel ConvertirENToViewModel(Desafio en)
        {
            DesafioViewModel des = new DesafioViewModel();
            des.Id= en.Id;
            des.Nombre = en.Nombre;
            des.Descripcion = en.Descripcion;
            return des;
        }
        public IList<DesafioViewModel> ConvertirListENToViewModel(IList<Desafio> ens)
        {
            IList<DesafioViewModel> desafios = new List<DesafioViewModel>();
            foreach (Desafio en in ens)
            {
                desafios.Add(ConvertirENToViewModel(en));
            }
            return desafios;

        }
    }
}
