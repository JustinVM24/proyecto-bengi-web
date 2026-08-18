using LabControl.Web.Models.Equipos;
using LabControl.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace LabControl.Web.Controllers
{
    public class EquiposController : Controller
    {
        private readonly EquipoApiService _equipoApiService;

        public EquiposController(EquipoApiService equipoApiService)
        {
            _equipoApiService = equipoApiService;
        }
        public async Task<IActionResult> Index()
        {
            var equipos = await _equipoApiService.GetEquiposAsync();
            return View(equipos);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var vm = new EquipoCreateViewModel
            {
                Categorias = await _equipoApiService.GetCategoriasAsync(),
                Ubicaciones = await _equipoApiService.GetUbicacionesAsync(),
                EstadosEquipo = await _equipoApiService.GetEstadosEquipoAsync()
            };
            return View(vm);
        }
        [HttpPost]
        public async Task<IActionResult> Create(EquipoCreateViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.Categorias = await _equipoApiService.GetCategoriasAsync();
                vm.Ubicaciones = await _equipoApiService.GetUbicacionesAsync();
                vm.EstadosEquipo = await _equipoApiService.GetEstadosEquipoAsync();
                return View(vm);
            }
            var ok = await _equipoApiService.CreateEquipoAsync(vm.Equipo);
            if(!ok)
            {
                ModelState.AddModelError(string.Empty, "No se pudo guardar el equipo.");
                vm.Categorias = await _equipoApiService.GetCategoriasAsync();
                vm.Ubicaciones = await _equipoApiService.GetUbicacionesAsync();
                vm.EstadosEquipo = await _equipoApiService.GetEstadosEquipoAsync();
                return View(vm);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
