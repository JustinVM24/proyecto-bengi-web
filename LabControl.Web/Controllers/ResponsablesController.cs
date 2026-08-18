using System.Runtime.CompilerServices;
using LabControl.Web.Models.Responsable;
using LabControl.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace LabControl.Web.Controllers
{
    public class ResponsablesController : Controller
    {

        private readonly ResponsableApiService _responsableApiService;

        public ResponsablesController(ResponsableApiService responsableApiService)
        {
            _responsableApiService = responsableApiService;
        }

        public async Task<IActionResult> Index()
        {
            var responsables = await _responsableApiService.GetResponsablesAsync();
            return View(responsables);
        }

        [HttpGet]

        public async Task<IActionResult> create()
        {
            return View(new ResponsableCreateDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create(ResponsableCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }
            var ok = await _responsableApiService.CreateResponsableAsync(dto);
            if (ok)
            {
                ModelState.AddModelError(string.Empty, "No se pudó guardar el responsable");
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
