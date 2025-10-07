using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaRelojMarcador.Entities;
using SistemaRelojMarcador.Services.Interfaces;

namespace SistemaRelojMarcador.Pages
{
    public class EditarIdentificacionModel : PageModel
    {
        private readonly ITipoIdentificacionService _tipoIdentificacionService;

        public EditarIdentificacionModel(ITipoIdentificacionService tipoIdentificacionService)
        {
            _tipoIdentificacionService = tipoIdentificacionService;
        }

        [BindProperty]
        public int IdTipoIdentificacion { get; set; }

        [BindProperty]
        public string NombreTipo { get; set; } = string.Empty;

        [BindProperty]
        public string Descripcion { get; set; } = string.Empty;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            try
            {
                // Verificar sesión y permisos
                var identificacion = HttpContext.Session.GetString("UsuarioIdentificacion");
                if (string.IsNullOrEmpty(identificacion))
                {
                    HttpContext.Session.SetString("ErrorMessage", "Por favor inicie sesión");
                    return RedirectToPage("/Login");
                }

                var usuarioRol = HttpContext.Session.GetString("UsuarioRol");
                if (usuarioRol?.Trim() != "1")
                {
                    return RedirectToPage("/AccessDenied");
                }

                // Obtener el tipo de identificación por ID
                var tipo = await _tipoIdentificacionService.ObtenerPorId(id);
                if (tipo == null)
                {
                    TempData["ErrorMessage"] = "Tipo de identificación no encontrado";
                    return RedirectToPage("/TiposIdentificacion");
                }

                // Cargar los datos en las propiedades
                IdTipoIdentificacion = tipo.IdTipoIdentificacion;
                NombreTipo = tipo.NombreTipo;
                Descripcion = tipo.Descripcion;

                return Page();
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error al cargar el tipo de identificación: {ex.Message}";
                return RedirectToPage("/TiposIdentificacion");
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                // Verificar sesión y permisos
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

                var regex = new System.Text.RegularExpressions.Regex("^[A-Za-zÁÉÍÓÚáéíóúÑñ\\s]+$");
                if (!regex.IsMatch(NombreTipo))
                {
                    ModelState.AddModelError("NombreTipo", "El nombre solo puede contener letras y espacios");
                    return Page();
                }

                if (!string.IsNullOrEmpty(Descripcion) && Descripcion.Length > 100)
                {
                    ModelState.AddModelError("Descripcion", "La descripción no puede exceder 100 caracteres");
                    return Page();
                }

                if (!ModelState.IsValid)
                {
                    return Page();
                }

                // OBTENER EL TIPO ACTUAL PARA PRESERVAR EL ESTADO
                var tipoActual = await _tipoIdentificacionService.ObtenerPorId(IdTipoIdentificacion);
                if (tipoActual == null)
                {
                    TempData["ErrorMessage"] = "Tipo de identificación no encontrado";
                    return RedirectToPage("/TiposIdentificacion");
                }

                // Crear objeto con los datos actualizados
                var tipoActualizado = new TipoIdentificacion
                {
                    IdTipoIdentificacion = IdTipoIdentificacion,
                    NombreTipo = NombreTipo.Trim(),
                    Descripcion = Descripcion?.Trim() ?? string.Empty,
                    Estado = tipoActual.Estado  
                };

                // Obtener usuario para auditoría
                var usuario = HttpContext.Session.GetString("UsuarioIdentificacion") ?? "Sistema";

                // Actualizar el registro
                var resultado = await _tipoIdentificacionService.Actualizar(tipoActualizado, usuario);

                if (resultado > 0)
                {
                    TempData["SuccessMessage"] = $"Tipo de identificación '{NombreTipo}' actualizado exitosamente";
                    return RedirectToPage("/TiposIdentificacion");
                }
                else
                {
                    TempData["ErrorMessage"] = "No se pudo actualizar el tipo de identificación";
                    return Page();
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error al actualizar el tipo de identificación: {ex.Message}";
                return Page();
            }
        }
    }
}