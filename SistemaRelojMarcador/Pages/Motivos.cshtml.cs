using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RelojMarcador.Services.Interfaces;
using SistemaRelojMarcador.Entities;

namespace SistemaRelojMarcador.Pages
{
    public class MotivosModel : PageModel
    {
        private readonly IMotivoAusenciaService _motivoAusenciaService;

        public MotivosModel(IMotivoAusenciaService motivoAusenciaService)
        {
            _motivoAusenciaService = motivoAusenciaService;
        }

        public IEnumerable<MotivoAusencia> MotivosAusencia { get; set; } = new List<MotivoAusencia>();

        public async Task OnGetAsync()
        {
            try
            {
                // Verificar sesi�n
                var identificacion = HttpContext.Session.GetString("UsuarioIdentificacion");
                if (string.IsNullOrEmpty(identificacion))
                {
                    HttpContext.Session.SetString("ErrorMessage", "Por favor inicie sesi�n para utlizar el sistema");
                    Response.Redirect("/Login");
                    return;
                }

                // Verificar si es administrador (rol 1)
                var usuarioRol = HttpContext.Session.GetString("UsuarioRol");
                if (usuarioRol?.Trim() != "1")
                {
                    Response.Redirect("/AccessDenied");
                    return;
                }

                // Cargar motivos de ausencia desde el servicio
                MotivosAusencia = await _motivoAusenciaService.ObtenerTodos();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                TempData["ErrorMessage"] = "Error al cargar los motivos de ausencia";
                MotivosAusencia = new List<MotivoAusencia>();
            }
        }

        public async Task<IActionResult> OnPostEliminarAsync(int id)
        {
            try
            {
                // Verificar sesi�n y permisos
                var identificacion = HttpContext.Session.GetString("UsuarioIdentificacion");
                if (string.IsNullOrEmpty(identificacion))
                {
                    return RedirectToPage("/Login");
                }

                // Obtener usuario para auditor�a
                var usuario = HttpContext.Session.GetString("UsuarioIdentificacion") ?? "Sistema";

                // Intentar eliminar
                var resultado = await _motivoAusenciaService.Eliminar(id, usuario);

                if (resultado > 0)
                {
                    TempData["SuccessMessage"] = "Motivo de ausencia eliminado correctamente";
                }
                else
                {
                    TempData["ErrorMessage"] = "No se pudo eliminar el motivo de ausencia";
                }
            }
            catch (InvalidOperationException ex)
            {
                // Mostrar mensaje espec�fico de relaciones
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error al eliminar el motivo de ausencia: {ex.Message}";
            }

            return RedirectToPage("/Motivos");
        }
    }
}
