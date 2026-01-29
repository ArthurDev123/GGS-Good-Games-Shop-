using ApplicationCore.Domain.EN;
using GGS.Models;
using System.Collections.Generic;

namespace GGS.Assemblers
{
    public class ModeradorAssembler
    {
        public ModeradorViewModel ConvertirENToViewModel(Moderador en)
        {
            ModeradorViewModel mod = new ModeradorViewModel();
            mod.Id = en.Id;
            mod.Correo = en.Correo;
            // Nota: Por seguridad, no se incluye la contraseña en el ViewModel de visualización
            mod.Contraseña = string.Empty;
            mod.ConfirmarContraseña = string.Empty;
            mod.CantidadReportes = en.Reportes?.Count ?? 0;
            mod.CantidadSoportes = en.Soportes?.Count ?? 0;

            // Convertir reportes si existen
            if (en.Reportes != null)
            {
                foreach (var reporte in en.Reportes)
                {
                    mod.Reportes.Add(new ReporteInfoViewModel
                    {
                        Id = reporte.Id,
                        UsuarioReportado = reporte.UsuarioReportado,
                        Motivo = reporte.Motivo,
                        Fecha = reporte.Fecha,
                        Estado = reporte.Estado.ToString()
                    });
                }
            }

            // Convertir soportes si existen
            if (en.Soportes != null)
            {
                foreach (var soporte in en.Soportes)
                {
                    mod.Soportes.Add(new SoporteInfoViewModel
                    {
                        Id = soporte.Id,
                        Asunto = $"Soporte #{soporte.Id}", // Generar asunto basado en ID
                        Descripcion = soporte.Descripcion,
                        Fecha = DateTime.Now, // La entidad Soporte no tiene fecha, usar fecha actual
                        Estado = soporte.Estado.ToString()
                    });
                }
            }

            return mod;
        }

        public IList<ModeradorViewModel> ConvertirListENToViewModel(IList<Moderador> ens)
        {
            IList<ModeradorViewModel> moderadores = new List<ModeradorViewModel>();
            foreach (Moderador en in ens)
            {
                moderadores.Add(ConvertirENToViewModel(en));
            }
            return moderadores;
        }
    }
}