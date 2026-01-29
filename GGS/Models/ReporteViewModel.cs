using ApplicationCore.Domain.EN;
using ApplicationCore.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace GGS.Models
{
    public class ReporteViewModel
    {
 [ScaffoldColumn(false)]
        public long Id { get; set; }

        [Display(Prompt = "Indica el usuario reportado", Description = "Usuario que está siendo reportado", Name = "Usuario Reportado")]
        [Required(ErrorMessage = "Debe indicar el usuario reportado.")]
        [StringLength(maximumLength: 100, ErrorMessage = "El nombre de usuario no puede tener más de 100 caracteres.")]
        public string UsuarioReportado { get; set; } = string.Empty;

        [Display(Prompt = "Indica el motivo del reporte", Description = "Motivo del reporte", Name = "Motivo")]
        [Required(ErrorMessage = "Debe indicar un motivo para el reporte.")]
        [StringLength(maximumLength: 500, ErrorMessage = "El motivo no puede tener más de 500 caracteres.")]
        public string Motivo { get; set; } = string.Empty;

      [Display(Name = "Fecha del Reporte")]
        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}", ApplyFormatInEditMode = false)]
        public DateTime Fecha { get; set; }

        [Display(Name = "Estado")]
        [Required(ErrorMessage = "Debe indicar un estado para el reporte")]
        public EstadoReporte Estado { get; set; }

        [Display(Name = "Usuario que reporta")]
        public string? NombreUsuarioReportante { get; set; }

        [Display(Name = "ID Usuario")]
        public long? UsuarioId { get; set; }

   // Propiedad para mostrar la cantidad de moderadores asignados
     public int CantidadModeradoresAsignados { get; set; }

        // Lista de moderadores asignados a este reporte
   public IList<ModeradorInfoViewModel> Moderadores { get; set; } = new List<ModeradorInfoViewModel>();
    }

    // ViewModel auxiliar para mostrar informaci�n b�sica de moderadores
    public class ModeradorInfoViewModel
    {
        public long Id { get; set; }
public string Correo { get; set; } = string.Empty;
    }
}