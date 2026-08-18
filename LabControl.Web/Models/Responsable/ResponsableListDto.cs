namespace LabControl.Web.Models.Responsable
{
    public class ResponsableListDto
    {
        public int IdResponsable { get; set; }
        public string Identificacion { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public string? Correo { get; set; }
        public string TipoResponsable { get; set; } = string.Empty;
        public bool Activo { get; set; }
    }
}