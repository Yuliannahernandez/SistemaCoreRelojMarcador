using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using RelojMarcador.Entities;
using RelojMarcador.Services.Interfaces;
using SistemaRelojMarcador.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SistemaRelojMarcador.Pages
{
    public class HorariosModel : PageModel
    {
        private readonly IHorarioService _horarioService;
        private readonly IAreaService _areaService;

        public List<Horario> ListaHorarios { get; set; } = new();
        public List<Area> ListaAreas { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string IdentificacionFuncionario { get; set; }

        [BindProperty]
        public Horario NuevoHorario { get; set; } = new() { Detalles = new List<DetalleHorario>() };

        public List<string> DiasSemana { get; } = new()
        {
            "LUNES", "MARTES", "MIERCOLES", "JUEVES", "VIERNES", "SABADO", "DOMINGO"
        };

        public HorariosModel(IHorarioService horarioService, IAreaService areaService)
        {
            _horarioService = horarioService;
            _areaService = areaService;
        }

        public async Task OnGetAsync()
        {
            if (!string.IsNullOrEmpty(IdentificacionFuncionario))
            {
                ListaHorarios = await _horarioService.ObtenerHorariosPorFuncionarioAsync(IdentificacionFuncionario);

                foreach (var horario in ListaHorarios)
                {
                    horario.Detalles = await _horarioService.ObtenerDetalleHorariosAsync(horario.IdHorario);
                }
            }

            ListaAreas = await _areaService.ObtenerTodas();
        }

        public async Task<IActionResult> OnPostCrearAsync()
        {
            System.Diagnostics.Debug.WriteLine("===== ENTRANDO A OnPostCrearAsync =====");

            if (string.IsNullOrEmpty(IdentificacionFuncionario))
            {
                System.Diagnostics.Debug.WriteLine($"ERROR: IdentificacionFuncionario está vacío");
                ModelState.AddModelError("", "Debe ingresar la identificación del funcionario.");
                await OnGetAsync();
                return Page();
            }

            System.Diagnostics.Debug.WriteLine($"IdentificacionFuncionario: {IdentificacionFuncionario}");
            System.Diagnostics.Debug.WriteLine($"NuevoHorario es null? {NuevoHorario == null}");
            System.Diagnostics.Debug.WriteLine($"NuevoHorario.IdArea: {NuevoHorario?.IdArea}");
            System.Diagnostics.Debug.WriteLine($"NuevoHorario.Detalles es null? {NuevoHorario?.Detalles == null}");
            System.Diagnostics.Debug.WriteLine($"NuevoHorario.Detalles.Count: {NuevoHorario?.Detalles?.Count}");

           
            if (NuevoHorario?.Detalles != null)
            {
                for (int i = 0; i < NuevoHorario.Detalles.Count; i++)
                {
                    var d = NuevoHorario.Detalles[i];
                    System.Diagnostics.Debug.WriteLine($"Detalle {i}: Día={d.DiaSemana}, Ingreso={d.HoraIngreso}, Salida={d.HoraSalida}, MinGracia={d.MinutosGracia}");
                }
            }

            try
            {
                var detallesValidos = NuevoHorario.Detalles
                    .Where(d => !string.IsNullOrWhiteSpace(d.DiaSemana) &&
                               !string.IsNullOrWhiteSpace(d.HoraIngreso) &&
                               !string.IsNullOrWhiteSpace(d.HoraSalida))
                    .Select(d => new DetalleHorario
                    {
                        DiaSemana = d.DiaSemana.Trim().ToUpper(),
                        HoraIngreso = d.HoraIngreso.Trim(),
                        HoraSalida = d.HoraSalida.Trim(),
                        MinutosGracia = d.MinutosGracia > 0 ? d.MinutosGracia : 15
                    })
                    .ToList();

                System.Diagnostics.Debug.WriteLine($"Detalles válidos después del filtro: {detallesValidos.Count}");

                if (!detallesValidos.Any())
                {
                    System.Diagnostics.Debug.WriteLine("ERROR: No hay detalles válidos");
                    ModelState.AddModelError("", "Debe completar al menos un día de la semana con sus horas.");
                    await OnGetAsync();
                    return Page();
                }

                if (NuevoHorario.IdArea <= 0)
                {
                    System.Diagnostics.Debug.WriteLine($"ERROR: IdArea inválido: {NuevoHorario.IdArea}");
                    ModelState.AddModelError("", "Debe seleccionar un área válida.");
                    await OnGetAsync();
                    return Page();
                }

                var horarioACrear = new Horario
                {
                    IdentificacionFuncionario = IdentificacionFuncionario,
                    IdArea = NuevoHorario.IdArea,
                    NombreHorario = $"Horario {DateTime.Now:yyyy-MM-dd HH:mm}",
                    FechaInicio = DateTime.Now,
                    Estado = "ACTIVO",
                    Detalles = detallesValidos
                };

                System.Diagnostics.Debug.WriteLine("Llamando a _horarioService.CrearHorarioAsync...");
                bool exito = await _horarioService.CrearHorarioAsync(horarioACrear);
                System.Diagnostics.Debug.WriteLine($"Resultado del servicio: {exito}");

                if (exito)
                {
                    TempData["Mensaje"] = "Horario creado exitosamente.";
                    return RedirectToPage(new { identificacionFuncionario = IdentificacionFuncionario });
                }

                System.Diagnostics.Debug.WriteLine("ERROR: El servicio retornó false");
                ModelState.AddModelError("", "Error al crear el horario.");
                await OnGetAsync();
                return Page();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"EXCEPCIÓN: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"STACK: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"INNER: {ex.InnerException.Message}");
                }

                ModelState.AddModelError("", $"Error: {ex.Message}");
                await OnGetAsync();
                return Page();
            }
        }

        public async Task<IActionResult> OnPostEliminarAsync(int id)
        {
            try
            {
                bool exito = await _horarioService.EliminarHorarioAsync(id);
                if (exito)
                    return RedirectToPage(new { identificacionFuncionario = IdentificacionFuncionario });

                ModelState.AddModelError("", "Error al eliminar el horario.");
                return Page();
            }
            catch
            {
                ModelState.AddModelError("", "Error al eliminar el horario.");
                return Page();
            }
        }

        public async Task<IActionResult> OnPostEliminarDetalleAsync(int idDetalle)
        {
            try
            {
                await _horarioService.EliminarDetalleHorarioAsync(idDetalle);
                return RedirectToPage(new { identificacionFuncionario = IdentificacionFuncionario });
            }
            catch
            {
                ModelState.AddModelError("", "Error al eliminar el detalle del horario.");
                return Page();
            }
        }
    }
}
