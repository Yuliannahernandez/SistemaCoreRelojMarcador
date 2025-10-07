using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaRelojMarcador.Entities;
using SistemaRelojMarcador.Services.Interfaces;

namespace SistemaRelojMarcador.Pages
{
    public class RolesModel : PageModel
    {
        private readonly IRolService _rolService;

        public RolesModel(IRolService rolService)
        {
            _rolService = rolService;
        }

        public List<Rol> Roles { get; set; } = new List<Rol>();

        [BindProperty]
        public int IdRol { get; set; }

        [BindProperty]
        public string NombreRol { get; set; } = string.Empty;

        [BindProperty]
        public string? Descripcion { get; set; }

        [BindProperty]
        public string Estado { get; set; } = "ACTIVO";

        [BindProperty]
        public string Accion { get; set; } = string.Empty;

        public async Task OnGetAsync()
        {
            await CargarRoles();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            try
            {

                // Obtener datos del usuario actual para la bit�cora
                var usuarioActual = HttpContext.Session.GetString("UsuarioIdentificacion") ?? "1182203331";
                var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
                var userAgent = Request.Headers["User-Agent"].ToString();

                if (Accion == "Crear")
                {
                    var nuevoRol = new Rol
                    {
                        NombreRol = NombreRol,
                        Descripcion = Descripcion ?? string.Empty,
                        Estado = Estado
                    };

                    var resultado = await _rolService.Crear(nuevoRol, usuarioActual, ip, userAgent);

                    if (resultado > 0)
                    {
                        TempData["Mensaje"] = "Rol creado exitosamente.";
                    }
                    else
                    {
                        TempData["Error"] = "No se pudo crear el rol.";
                    }
                }
                else if (Accion == "Editar")
                {
                    var rolActualizar = new Rol
                    {
                        IdRol = IdRol,
                        NombreRol = NombreRol,
                        Descripcion = Descripcion ?? string.Empty,
                        Estado = Estado
                    };

                    var resultado = await _rolService.Actualizar(rolActualizar, usuarioActual, ip, userAgent);

                    if (resultado > 0)
                    {
                        TempData["Mensaje"] = "Rol actualizado exitosamente.";
                    }
                    else
                    {
                        TempData["Error"] = "No se pudo actualizar el rol.";
                    }
                }
                else if (Accion == "Eliminar")
                {
                    // Verificar si tiene relaciones
                    var tieneRelacion = await _rolService.ExisteRelacion(IdRol);
                    if (tieneRelacion)
                    {
                        TempData["Error"] = "No se puede eliminar un registro con datos relacionados.";
                    }
                    else
                    {
                        var resultado = await _rolService.Eliminar(IdRol, usuarioActual, ip, userAgent);

                        if (resultado > 0)
                        {
                            TempData["Mensaje"] = "Rol eliminado exitosamente.";
                        }
                        else
                        {
                            TempData["Error"] = "No se pudo eliminar el rol.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToPage();
        }

        private async Task CargarRoles()
        {
            try
            {
                var roles = await _rolService.ObtenerTodos();
                Roles = roles.ToList();
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error al cargar roles: {ex.Message}";
                Roles = new List<Rol>();
            }
        }
    }
}