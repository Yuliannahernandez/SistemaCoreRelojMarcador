using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RelojMarcador.Services.Interfaces;
using SistemaRelojMarcador.Entities;

namespace SistemaRelojMarcador.Pages
{
    public class EditarInconsistenciaModel : PageModel
    {
        private readonly ITipoInconsistenciaService _tipoInconsistenciaService;

        public EditarInconsistenciaModel(ITipoInconsistenciaService tipoInconsistenciaService)
        {
            _tipoInconsistenciaService = tipoInconsistenciaService;
        }

        [BindProperty]
        public int IdTipoInconsistencia { get; set; }

        [BindProperty]
        public string NombreTipo { get; set; } = string.Empty;

        [BindProperty]
        public string Descripcion { get; set; } = string.Empty;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            try
            {
                // Verificar sesi�n y permisos
                var identificacion = HttpContext.Session.GetString("UsuarioIdentificacion");
                if (string.IsNullOrEmpty(identificacion))
                {
                    HttpContext.Session.SetString("ErrorMessage", "Por favor inicie sesi�n");
                    return RedirectToPage("/Login");
                }

                var usuarioRol = HttpContext.Session.GetString("UsuarioRol");
                if (usuarioRol?.Trim() != "1")
                {
                    return RedirectToPage("/AccessDenied");
                }

                // Obtener el tipo de inconsistencia por ID
                var tipo = await _tipoInconsistenciaService.ObtenerPorId(id);
                if (tipo == null)
                {
                    TempData["ErrorMessage"] = "Tipo de inconsistencia no encontrado";
                    return RedirectToPage("/TiposInconsistencia");
                }

                // Cargar los datos en las propiedades
                IdTipoInconsistencia = tipo.IdTipoInconsistencia;
                NombreTipo = tipo.NombreTipo;
                Descripcion = tipo.Descripcion;

                return Page();
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error al cargar el tipo de inconsistencia: {ex.Message}";
                return RedirectToPage("/TiposInconsistencia");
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

                if (!ModelState.IsValid)
                {
                    return Page();
                }

                // Crear objeto con los datos actualizados
                var tipoActualizado = new TipoInconsistencia
                {
                    IdTipoInconsistencia = IdTipoInconsistencia,
                    NombreTipo = NombreTipo.Trim(),
                    Descripcion = Descripcion?.Trim() ?? string.Empty
                };

                // Obtener usuario para auditor�a
                var usuario = HttpContext.Session.GetString("UsuarioIdentificacion") ?? "Sistema";

                // Actualizar el registro
                var resultado = await _tipoInconsistenciaService.Actualizar(tipoActualizado, usuario);

                if (resultado > 0)
                {
                    TempData["SuccessMessage"] = $"Tipo de inconsistencia '{NombreTipo}' actualizado exitosamente";
                    return RedirectToPage("/TiposInconsistencia");
                }
                else
                {
                    TempData["ErrorMessage"] = "No se pudo actualizar el tipo de inconsistencia";
                    return Page();
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error al actualizar el tipo de inconsistencia: {ex.Message}";
                return Page();
            }
        }
    }
}
