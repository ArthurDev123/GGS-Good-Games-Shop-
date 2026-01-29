using ApplicationCore.Domain.EN;
using GGS.Models;
using System.Collections.Generic;

namespace GGS.Assemblers
{
    public class VideojuegoAssembler
    {
        public VideojuegoViewModel ConvertirENToViewModel(Videojuego en)
        {
            VideojuegoViewModel videojuego = new VideojuegoViewModel();
            videojuego.Id = en.Id;
            videojuego.Name = en.Name;
            videojuego.Precio = (float)en.Precio; // Conversión a decimal
            videojuego.CategoriaId = en.Categoria?.Id ?? 0;
            videojuego.CategoriaNombre = en.Categoria?.Nombre ?? "Sin categoría";
            
            // Convertir imagen a base64 si existe
            if (en.Imagen != null && en.Imagen.Length > 0)
            {
                videojuego.ImagenBase64 = Convert.ToBase64String(en.Imagen);
            }
            
            return videojuego;
        }

        public IList<VideojuegoViewModel> ConvertirListENToViewModel(IList<Videojuego> ens)
        {
            IList<VideojuegoViewModel> videojuegos = new List<VideojuegoViewModel>();
            foreach (Videojuego en in ens)
            {
                videojuegos.Add(ConvertirENToViewModel(en));
            }
            return videojuegos;
        }
    }
}