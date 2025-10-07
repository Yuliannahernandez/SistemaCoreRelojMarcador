using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaRelojMarcador.Entities;
using SistemaRelojMarcador.Services.Implementations;
using SistemaRelojMarcador.Services.Interfaces;

namespace SistemaRelojMarcador.Pages
{
    public class TiposIdentificacionModel : PageModel
    {
        private readonly ITipoIdentificacionService _identificacionService;

        public TiposIdentificacionModel(ITipoIdentificacionService tipoIdentificacionService)
        {
            _identificacionService = tipoIdentificacionService;
        }

        public IEnumerable<TipoIdentificacion> TiposIdentificacion { get; set; } = new List<TipoIdentificacion>();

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

                // Cargar tipos de identificaci�n desde el servicio
                TiposIdentificacion = await _identificacionService.ObtenerTodos();

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                TempData["ErrorMessage"] = "Error al cargar los tipos de identificaci�n";
                TiposIdentificacion = new List<TipoIdentificacion>();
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
                var resultado = await _identificacionService.Eliminar(id, usuario);

                if (resultado > 0)
                {
                    TempData["SuccessMessage"] = "Tipo de identificaci�n eliminado correctamente";
                }
                else
                {
                    TempData["ErrorMessage"] = "No se pudo eliminar el tipo de identificaci�n";
                }
            }
            catch (InvalidOperationException ex)
            {
                // Mostrar mensaje espec�fico de relaciones
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error al eliminar el tipo de identificaci�n: {ex.Message}";
            }

            return RedirectToPage("/TiposIdentificacion");
        }
    }
}
