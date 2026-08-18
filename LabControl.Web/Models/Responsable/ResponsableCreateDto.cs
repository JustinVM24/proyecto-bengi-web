using System.ComponentModel.DataAnnotations;

namespace LabControl.Web.Models.Responsable
{
    public class ResponsableCreateDto
    {
        [Required]
        public string Identificacion { get; set; } = string.Empty;

        [Required]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        public string Apellido1 { get; set; } = string.Empty;

        public string? Apellido2 { get; set; }
        public string? Telefono { get; set; }
        public string? Correo { get; set; }

        [Required]
        public string TipoResponsable { get; set; } = string.Empty;

        public bool Activo { get; set; } = true;
    }
}