using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RelojMarcador.Entities;
using RelojMarcador.Services.Interfaces;
using SistemaRelojMarcador.Entities;
using SistemaRelojMarcador.Services.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SistemaRelojMarcador.Pages
{
    public class AreaFuncionarioModel : PageModel
    {
        private readonly IAreaFuncionarioService _service;
        private readonly IAreaService _areaService;
        private readonly IFuncionarioService _funcionarioService;

        public AreaFuncionarioModel(
            IAreaFuncionarioService service,
            IAreaService areaService,
            IFuncionarioService funcionarioService)
        {
            _service = service;
            _areaService = areaService;
            _funcionarioService = funcionarioService;
        }

        [BindProperty(SupportsGet = true)]
        public string IdentificacionFuncionario { get; set; }

        public Funcionario FuncionarioSeleccionado { get; set; }

        public List<FuncionarioArea> ListaAsignadas { get; set; } = new();
        public List<Area> ListaAreasDisponibles { get; set; } = new();

        // GET: Carga datos del funcionario
        public async Task OnGetAsync(string identificacionFuncionario)
        {
            IdentificacionFuncionario = identificacionFuncionario;

            // Funcionario
            FuncionarioSeleccionado = await _funcionarioService.ObtenerPorIdentificacion(identificacionFuncionario);

            // �reas asignadas
            ListaAsignadas = await _service.GetByFuncionarioAsync(identificacionFuncionario);

            // �reas disponibles
            var todas = await _areaService.ObtenerTodas();
            var asignadasIds = ListaAsignadas.Select(a => a.IdArea).ToList();
            ListaAreasDisponibles = todas.Where(a => !asignadasIds.Contains(a.IdArea)).ToList();
        }

        // POST: Asignar nueva �rea
        public async Task<IActionResult> OnPostAsignarAsync(int idArea, string identificacionFuncionario)
        {
            if (string.IsNullOrEmpty(identificacionFuncionario) || idArea == 0)
            {
                TempData["Error"] = "Debe seleccionar un �rea v�lida.";
                return RedirectToPage(new { identificacionFuncionario });
            }

            await _service.AsignarAreaAsync(identificacionFuncionario, idArea);
            TempData["Success"] = "�rea asignada correctamente.";
            return RedirectToPage(new { identificacionFuncionario });
        }

        // POST: Eliminar asignaci�n
        public async Task<IActionResult> OnPostEliminarAsync(int idFuncionarioArea, string identificacionFuncionario)
        {
            if (await _service.EliminarAreaAsync(idFuncionarioArea) == false)
            {
                TempData["Error"] = "No se puede eliminar un registro con datos relacionados.";
            }
            else
            {
                TempData["Success"] = "�rea eliminada correctamente.";
            }

            return RedirectToPage(new { identificacionFuncionario });
        }
    }
}
