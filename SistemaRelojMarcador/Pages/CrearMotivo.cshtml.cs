using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RelojMarcador.Services.Interfaces;
using SistemaRelojMarcador.Entities;

namespace SistemaRelojMarcador.Pages
{
    public class CrearMotivoModel : PageModel
    {
        private readonly IMotivoAusenciaService _motivoAusenciaService;

        public CrearMotivoModel(IMotivoAusenciaService motivoAusenciaService)
        {
            _motivoAusenciaService = motivoAusenciaService;
        }

        [BindProperty]
        public string NombreMotivo { get; set; } = string.Empty;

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
                if (string.IsNullOrWhiteSpace(NombreMotivo))
                {
                    ModelState.AddModelError("NombreMotivo", "El nombre del motivo es requerido");
                    return Page();
                }

                if (NombreMotivo.Length > 40)
                {
                    ModelState.AddModelError("NombreMotivo", "El nombre no puede exceder 40 caracteres");
                    return Page();
                }

                // Validar formato del nombre (solo letras y espacios)
                var regex = new System.Text.RegularExpressions.Regex("^[A-Za-z������������\\s]+$");
                if (!regex.IsMatch(NombreMotivo))
                {
                    ModelState.AddModelError("NombreMotivo", "El nombre solo puede contener letras y espacios");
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

                // Crear el nuevo motivo
                var nuevoMotivo = new MotivoAusencia
                {
                    NombreMotivo = NombreMotivo.Trim(),
                    Descripcion = Descripcion?.Trim() ?? string.Empty
                };

                // Obtener usuario para auditor�a
                var usuario = HttpContext.Session.GetString("UsuarioIdentificacion") ?? "Sistema";

                // Llamar al servicio (que incluye la auditor�a)
                var idCreado = await _motivoAusenciaService.Crear(nuevoMotivo, usuario);

                TempData["SuccessMessage"] = $"Motivo de ausencia '{NombreMotivo}' creado exitosamente";
                return RedirectToPage("/Motivos");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error al crear el motivo de ausencia: {ex.Message}";
                return Page();
            }
        }
    }
}
