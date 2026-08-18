using LabControl.Web.Models.Categorias;
using LabControl.Web.Models.EstadosEquipo;
using LabControl.Web.Models.Ubicaciones;

namespace LabControl.Web.Models.Equipos
{
    public class EquipoCreateViewModel
    {
        public EquipoCreateDto Equipo { get; set; } = new();
        public List<CategoriaDto> Categorias { get; set; } = new();
        public List<UbicacionDto> Ubicaciones { get; set; } = new();
        public List<EstadoEquipoDto> EstadosEquipo { get; set; } = new();
    }
}
