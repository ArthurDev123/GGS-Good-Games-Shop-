using System;
using ApplicationCore.Domain.EN;
using GGS.Models;
using System.Collections.Generic;

namespace GGS.Assemblers
{
    public class SoporteAssembler
    {
        public SoporteViewModel ConvertirENToViewModel (Soporte en)
        {
            SoporteViewModel art = new()
            {
                Id = (int)en.Id,
                Nombre = en.Nombre,
                Descripcion = en.Descripcion,
                Estado = en.Estado.ToString(),
                UsuarioNombre = en.Usuario?.NombreUsuario ?? en.Usuario?.Apodo ?? "N/A"
            };
            return art;
        }

        public IList<SoporteViewModel> ConvertirListENToViewModel (IList<Soporte> ens)
        {
            IList<SoporteViewModel> soportes = new List<SoporteViewModel>();
            foreach (Soporte en in ens)
            {
                soportes.Add(ConvertirENToViewModel(en));
            }
            return soportes;
        }
    }
}
