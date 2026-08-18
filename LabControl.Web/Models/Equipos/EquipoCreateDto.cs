using System.ComponentModel.DataAnnotations;

namespace LabControl.Web.Models.Equipos
{
    public class EquipoCreateDto
    {
        [Required]
        public string Codigo { get; set; } = string.Empty;

        [Required]
        public string NombreEquipo { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        [Required]
        public string Marca { get; set; } = string.Empty;

        [Required]
        public string Modelo { get; set; } = string.Empty;

        [Required]
        public string Serie { get; set; } = string.Empty;

        public string? NumeroActivo { get; set; }
        public DateTime? FechaCompra { get; set; }
        public decimal? ValorEstimado { get; set; }
        public string? FotoUrl { get; set; }
        public string? Observaciones { get; set; }
        public bool Activo { get; set; } = true;

        [Required]
        public int IdCategoria { get; set; }

        [Required]
        public int IdUbicacion { get; set; }

        [Required]
        public int IdEstadoEquipo { get; set; }
    }
}
