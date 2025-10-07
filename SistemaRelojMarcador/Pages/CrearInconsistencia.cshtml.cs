using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RelojMarcador.Services.Interfaces;
using SistemaRelojMarcador.Entities;

namespace SistemaRelojMarcador.Pages
{
    public class CrearInconsistenciaModel : PageModel
    {
        private readonly ITipoInconsistenciaService _tipoInconsistenciaService;

        public CrearInconsistenciaModel(ITipoInconsistenciaService tipoInconsistenciaService)
        {
            _tipoInconsistenciaService = tipoInconsistenciaService;
        }

        [BindProperty]
        public string NombreTipo { get; set; } = string.Empty;

        [BindProperty]
        public string Descripcion { get; set; } = string.Empty;

        public void OnGet()
        {
            // Verificar sesi�n y permisos
            var identificacion = HttpContext.Session.GetString("UsuarioIdentificacion");
            if (string.IsNullOrEmpty(identificacion))
            {
                HttpContext.Session.SetString("ErrorMessage", "Por favor inicie sesi�n");
                Response.Redirect("/Login");
                return;
            }

            var usuarioRol = HttpContext.Session.GetString("UsuarioRol");
            if (usuarioRol?.Trim() != "1")
            {
                Response.Redirect("/AccessDenied");
                return;
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                // Verificar sesi�n y permisos
                var identificacion = HttpContext.Session.GetString("UsuarioIdentificacion");
                if (string.IsNullOrEmpty(identificacion))
                {
                    return RedirectToPage("/Login");
                }

                // Validaciones
                if (string.IsNullOrWhiteSpace(NombreTipo))
                {
                    ModelState.AddModelError("NombreTipo", "El nombre del tipo es requerido");
                    return Page();
                }

                if (NombreTipo.Length > 40)
                {
                    ModelState.AddModelError("NombreTipo", "El nombre no puede exceder 40 caracteres");
                    return Page();
                }

                // Validar formato del nombre (solo letras y espacios)
                var regex = new System.Text.RegularExpressions.Regex("^[A-Za-z������������\\s]+$");
                if (!regex.IsMatch(NombreTipo))
                {
                    ModelState.AddModelError("NombreTipo", "El nombre solo puede contener letras y espacios");
                    return Page();
                }

                if (!string.IsNullOrEmpty(Descripcion) && Descripcion.Length > 100)
                {
                    ModelState.AddModelError("Descripcion", "La descripci�n no puede exceder 100 caracteres");
                    return Page();
                }

                // Si hay errores de validaci�n, retornar la p�gina
                if (!ModelState.IsValid)
                {
                    return Page();
                }

                
                var nuevoTipo = new TipoInconsistencia
                {
                    NombreTipo = NombreTipo.Trim(),
                    Descripcion = Descripcion?.Trim() ?? string.Empty
                };

                // Obtener usuario para auditor�a
                var usuario = HttpContext.Session.GetString("UsuarioIdentificacion") ?? "Sistema";

                // Llamar al servicio (que incluye la auditor�a)
                var idCreado = await _tipoInconsistenciaService.Crear(nuevoTipo, usuario);

                TempData["SuccessMessage"] = $"Tipo de inconsistencia '{NombreTipo}' creado exitosamente";
                return RedirectToPage("/TiposInconsistencia");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error al crear el tipo de inconsistencia: {ex.Message}";
                return Page();
            }
        }
    }
}
