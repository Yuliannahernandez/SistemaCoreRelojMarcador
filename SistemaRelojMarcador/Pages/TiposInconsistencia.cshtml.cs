using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RelojMarcador.Services.Interfaces;
using SistemaRelojMarcador.Entities;

namespace SistemaRelojMarcador.Pages
{
    public class TiposInconsistenciaModel : PageModel
    {
        private readonly ITipoInconsistenciaService _tipoInconsistenciaService;

        public TiposInconsistenciaModel(ITipoInconsistenciaService tipoInconsistenciaService)
        {
            _tipoInconsistenciaService = tipoInconsistenciaService;
        }

        public IEnumerable<TipoInconsistencia> TiposInconsistencia { get; set; } = new List<TipoInconsistencia>();

        public async Task OnGetAsync()
        {
            try
            {
                // Verificar sesi�n
                var identificacion = HttpContext.Session.GetString("UsuarioIdentificacion");
                if (string.IsNullOrEmpty(identificacion))
                {
                    HttpContext.Session.SetString("ErrorMessage", "Por favor inicie sesi�n para utilizar el sistema");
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

                // Cargar tipos de inconsistencia desde el servicio
                TiposInconsistencia = await _tipoInconsistenciaService.ObtenerTodos();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                TempData["ErrorMessage"] = "Error al cargar los tipos de inconsistencia";
                TiposInconsistencia = new List<TipoInconsistencia>();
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
                var resultado = await _tipoInconsistenciaService.Eliminar(id, usuario);

                if (resultado > 0)
                {
                    TempData["SuccessMessage"] = "Tipo de inconsistencia eliminado correctamente";
                }
                else
                {
                    TempData["ErrorMessage"] = "No se pudo eliminar el tipo de inconsistencia";
                }
            }
            catch (InvalidOperationException ex)
            {
                // Mostrar mensaje espec�fico de relaciones
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error al eliminar el tipo de inconsistencia: {ex.Message}";
            }

            return RedirectToPage("/TiposInconsistencia");
        }
    }
}
