using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaRelojMarcador.Entities;
using SistemaRelojMarcador.Services.Interfaces;

namespace SistemaRelojMarcador.Pages
{
    public class CrearIdentificacionModel : PageModel
    {
        private readonly ITipoIdentificacionService _tipoIdentificacionService;

        public CrearIdentificacionModel(ITipoIdentificacionService tipoIdentificacionService)
        {
            _tipoIdentificacionService = tipoIdentificacionService;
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

                // Validaciones del nombre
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

                // Validaciones de la descripci�n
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

                // Crear el nuevo tipo
                var nuevoTipo = new TipoIdentificacion
                {
                    NombreTipo = NombreTipo.Trim(),
                    Descripcion = Descripcion?.Trim() ?? string.Empty
                };

                // Obtener usuario para auditor�a
                var usuario = HttpContext.Session.GetString("UsuarioIdentificacion") ?? "Sistema";

                // Llamar al servicio (que incluye la auditor�a)
                var idCreado = await _tipoIdentificacionService.Crear(nuevoTipo, usuario);

                TempData["SuccessMessage"] = $"Tipo de identificaci�n '{NombreTipo}' creado exitosamente";
                return RedirectToPage("/TiposIdentificacion");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error al crear el tipo de identificaci�n: {ex.Message}";
                return Page();
            }
        }
    }
}
