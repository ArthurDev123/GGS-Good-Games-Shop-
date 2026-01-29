using ApplicationCore.Domain.EN;
using GGS.Models;
using System.Collections.Generic;

namespace GGS.Assemblers
{
    public class ReporteAssembler
    {
        public ReporteViewModel ConvertirENToViewModel(Reporte en)
        {
            ReporteViewModel rep = new ReporteViewModel();
            rep.Id = en.Id;
            rep.UsuarioReportado = en.UsuarioReportado;
            rep.Motivo = en.Motivo;
            rep.Fecha = en.Fecha;
            rep.Estado = en.Estado;
            rep.UsuarioId = en.Usuario?.Id;
            rep.NombreUsuarioReportante = en.Usuario?.NombreUsuario ?? string.Empty;
            rep.CantidadModeradoresAsignados = en.Moderadores?.Count ?? 0;

            // Convertir moderadores si existen
            if (en.Moderadores != null)
            {
                foreach (var moderador in en.Moderadores)
                {
                    rep.Moderadores.Add(new ModeradorInfoViewModel
                    {
                        Id = moderador.Id,
                        Correo = moderador.Correo
                    });
                }
            }

            return rep;
        }

        public IList<ReporteViewModel> ConvertirListENToViewModel(IList<Reporte> ens)
        {
            IList<ReporteViewModel> reportes = new List<ReporteViewModel>();
            foreach (Reporte en in ens)
            {
                reportes.Add(ConvertirENToViewModel(en));
            }
            return reportes;
        }
    }
}