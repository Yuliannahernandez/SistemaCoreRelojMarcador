using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaRelojMarcador.Entities;
using RelojMarcador.Services.Interfaces;
using System.Collections.Generic;
using SistemaRelojMarcador.Services.Interfaces;

namespace SistemaRelojMarcador.Pages
{
    public class AdAreaModel : PageModel
    {
        private readonly IAreaService _areaService;
        private readonly IFuncionarioService _funcionarioService;

        public AdAreaModel(IAreaService areaService, IFuncionarioService funcionarioService)
        {
            _areaService = areaService;
            _funcionarioService = funcionarioService;
        }

        public List<Area> ListaAreas { get; set; } = new();
        public List<Funcionario> ListaFuncionarios { get; set; } = new();

        [BindProperty]
        public Area Area { get; set; } = new();

        public void OnGet()
        {
            ListaAreas = _areaService.GetAreas();
            ListaFuncionarios = _funcionarioService.ObtenerTodos().Result.ToList();
        }

        public IActionResult OnPostCreate()
        {
            if (!ModelState.IsValid) return Page();

            _areaService.InsertArea(Area);
            return RedirectToPage();
        }

        public IActionResult OnPostEdit()
        {
            if (!ModelState.IsValid) return Page();

            _areaService.UpdateArea(Area);
            return RedirectToPage();
        }

        public IActionResult OnPostDelete(int id)
        {
            _areaService.DeleteArea(id);
            return RedirectToPage();
        }
    }
}
