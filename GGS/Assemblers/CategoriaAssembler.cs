using ApplicationCore.Domain.EN;
using GGS.Models;
using System.Collections.Generic;
using System.Linq;

namespace GGS.Assemblers
{
    public class CategoriaAssembler
    {
        public CategoriaViewModel ConvertirENToViewModel(Categoria en)
        {
            CategoriaViewModel categoria = new CategoriaViewModel();
            categoria.Id = en.Id;
            categoria.Nombre = en.Nombre;
            categoria.Descripcion = en.Descripcion;
            categoria.CantidadVideojuegos = en.Videojuegos?.Count ?? 0;

            // Convertir los videojuegos a ViewModels
            if (en.Videojuegos != null && en.Videojuegos.Any())
            {
                foreach (var videojuego in en.Videojuegos)
                {
                    categoria.Videojuegos.Add(new VideojuegoInfoViewModel
                    {
                        Id = videojuego.Id,
                        Name = videojuego.Name,
                        Precio = videojuego.Precio
                    });
                }
            }

            return categoria;
        }

        public IList<CategoriaViewModel> ConvertirListENToViewModel(IList<Categoria> ens)
        {
            IList<CategoriaViewModel> categorias = new List<CategoriaViewModel>();
            foreach (Categoria en in ens)
            {
                categorias.Add(ConvertirENToViewModel(en));
            }
            return categorias;
        }
    }
}