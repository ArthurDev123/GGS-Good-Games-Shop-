using ApplicationCore.Domain.EN;
using GGS.Models;

namespace GGS.Assemblers
{
    public class InsigniaAssembler
    {
        public InsigniaViewModel ConvertirENToViewModel(Insignia en)
        {
            InsigniaViewModel ins = new InsigniaViewModel();
            ins.Id= en.Id;
            ins.RutaDelImg = en.RutaDelImg;
            ins.Perfil = en.Perfil;
            return ins;
        }
        public IList<InsigniaViewModel> ConvertirListENToViewModel(IList<Insignia> ens)
        {
            IList<InsigniaViewModel> insignia = new List<InsigniaViewModel>();
            foreach (Insignia en in ens)
            {
                insignia.Add(ConvertirENToViewModel(en));
            }
            return insignia;

        }
    }
}
