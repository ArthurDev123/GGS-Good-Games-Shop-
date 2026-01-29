using ApplicationCore.Domain.EN;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace GGS.Models
{
    public class ModeradorViewModel
    {
        [ScaffoldColumn(false)]
        public long Id { get; set; }

        [Display(Prompt = "Indica el correo del moderador", Description = "Correo electrónico del moderador", Name = "Correo")]
        [Required(ErrorMessage = "Debe indicar un correo para el moderador.")]
        [EmailAddress(ErrorMessage = "Debe indicar un correo válido.")]
        [StringLength(maximumLength: 150, ErrorMessage = "El correo no puede tener más de 150 caracteres.")]
        public string Correo { get; set; } = string.Empty;

        [Display(Prompt = "Indica la contraseña del moderador", Description = "Contraseña del moderador", Name = "Contraseña")]
        [Required(ErrorMessage = "Debe indicar una contraseña para el moderador.")]
        [StringLength(maximumLength: 100, MinimumLength = 6, ErrorMessage = "La contraseña debe tener entre 6 y 100 caracteres.")]
        [DataType(DataType.Password)]
        public string Contraseña { get; set; } = string.Empty;

        [Display(Name = "Confirmar Contraseña")]
        [DataType(DataType.Password)]
        [Compare("Contraseña", ErrorMessage = "Las contraseñas no coinciden.")]
        public string ConfirmarContraseña { get; set; } = string.Empty;

        // Propiedad para mostrar la cantidad de reportes asignados
        public int CantidadReportes { get; set; }

        // Propiedad para mostrar la cantidad de soportes asignados
        public int CantidadSoportes { get; set; }

        // Lista de reportes asignados a este moderador
        public IList<ReporteInfoViewModel> Reportes { get; set; } = new List<ReporteInfoViewModel>();

        // Lista de soportes asignados a este moderador
        public IList<SoporteInfoViewModel> Soportes { get; set; } = new List<SoporteInfoViewModel>();
    }

    // ViewModel auxiliar para mostrar información básica de reportes
    public class ReporteInfoViewModel
    {
        public long Id { get; set; }
        public string UsuarioReportado { get; set; } = string.Empty;
        public string Motivo { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public string Estado { get; set; } = string.Empty;
    }

    // ViewModel auxiliar para mostrar información básica de soportes
    public class SoporteInfoViewModel
    {
        public long Id { get; set; }
        public string Asunto { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public string Estado { get; set; } = string.Empty;
    }
}