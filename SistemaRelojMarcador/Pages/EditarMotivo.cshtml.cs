using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RelojMarcador.Services.Interfaces;
using SistemaRelojMarcador.Entities;

namespace SistemaRelojMarcador.Pages
{
    public class EditarMotivoModel : PageModel
    {
        private readonly IMotivoAusenciaService _motivoAusenciaService;

        public EditarMotivoModel(IMotivoAusenciaService motivoAusenciaService)
        {
            _motivoAusenciaService = motivoAusenciaService;
        }

        [BindProperty]
        public int IdMotivo { get; set; }

        [BindProperty]
        public string NombreMotivo { get; set; } = string.Empty;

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

                // Obtener el motivo de ausencia por ID
                var motivo = await _motivoAusenciaService.ObtenerPorId(id);
                if (motivo == null)
                {
                    TempData["ErrorMessage"] = "Motivo de ausencia no encontrado";
                    return RedirectToPage("/Motivos");
                }

                // Cargar los datos en las propiedades
                IdMotivo = motivo.IdMotivo;
                NombreMotivo = motivo.NombreMotivo;
                Descripcion = motivo.Descripcion;

                return Page();
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error al cargar el motivo de ausencia: {ex.Message}";
                return RedirectToPage("/Motivos");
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

                if (!ModelState.IsValid)
                {
                    return Page();
                }

                // Crear objeto con los datos actualizados
                var motivoActualizado = new MotivoAusencia
                {
                    IdMotivo = IdMotivo,
                    NombreMotivo = NombreMotivo.Trim(),
                    Descripcion = Descripcion?.Trim() ?? string.Empty
                };

                // Obtener usuario para auditor�a
                var usuario = HttpContext.Session.GetString("UsuarioIdentificacion") ?? "Sistema";

                // Actualizar el registro
                var resultado = await _motivoAusenciaService.Actualizar(motivoActualizado, usuario);

                if (resultado > 0)
                {
                    TempData["SuccessMessage"] = $"Motivo de ausencia '{NombreMotivo}' actualizado exitosamente";
                    return RedirectToPage("/Motivos");
                }
                else
                {
                    TempData["ErrorMessage"] = "No se pudo actualizar el motivo de ausencia";
                    return Page();
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error al actualizar el motivo de ausencia: {ex.Message}";
                return Page();
            }
        }
    }
}
