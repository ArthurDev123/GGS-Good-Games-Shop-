using ApplicationCore.Domain.EN;
using GGS.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace GGS.Assemblers
{
    public class UsuarioAssembler
    {
        public UsuarioViewModel ConvertirENToViewModel(Usuario en)
        {
            UsuarioViewModel usu = new UsuarioViewModel();
            usu.Id= en.Id;
            usu.NombreUsuario = en.NombreUsuario;
            usu.Correo = en.Correo;
            usu.Telefono = en.Telefono;
            usu.Apodo = en.Apodo;
            usu.Contraseña = en.Contraseña;
            usu.Foto = en.Foto;
            return usu;
        }
        public IList<UsuarioViewModel> ConvertirListENToViewModel(IList<Usuario> ens)
        {
            IList<UsuarioViewModel> usus = new List<UsuarioViewModel>();
            foreach (Usuario en in ens)
            {
                usus.Add(ConvertirENToViewModel(en));
            }
            return usus;               
            
        }
    }


}
