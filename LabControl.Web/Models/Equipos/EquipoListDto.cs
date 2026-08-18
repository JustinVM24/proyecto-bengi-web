namespace LabControl.Web.Models.Equipos
{
    public class EquipoListDto
    {
        public int IdEquipo { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string NombreEquipo { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public string Serie { get; set; } = string.Empty;
        public string? NumeroActivo { get; set; }
        public DateTime FechaRegistro { get; set; }
        public DateTime? FechaCompra { get; set; }
        public decimal? ValorEstimado { get; set; }
        public string? FotoUrl { get; set; }
        public string? Observaciones { get; set; }
        public bool Activo { get; set; }
        public int IdCategoria { get; set; }
        public string Categoria { get; set; } = string.Empty;
        public int IdUbicacion { get; set; }
        public string Ubicacion { get; set; } = string.Empty;
        public int IdEstadoEquipo { get; set; }
        public string EstadoEquipo { get; set; } = string.Empty;
    }
}
