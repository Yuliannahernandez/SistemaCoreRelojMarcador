using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaRelojMarcador.Entities;
using SistemaRelojMarcador.Services.Interfaces;

namespace SistemaRelojMarcador.Pages
{
    public class FuncionariosModel : PageModel
    {
        private readonly IFuncionarioService _funcionarioService;
        private readonly IRolService _rolService;
        private readonly ITipoIdentificacionService _tipoIdentificacionService;

        public FuncionariosModel(
            IFuncionarioService funcionarioService,
            IRolService rolService,
            ITipoIdentificacionService tipoIdentificacionService)
        {
            _funcionarioService = funcionarioService;
            _rolService = rolService;
            _tipoIdentificacionService = tipoIdentificacionService;
        }

        public List<Funcionario> Funcionarios { get; set; } = new List<Funcionario>();
        public List<Rol> RolesActivos { get; set; } = new List<Rol>();
        public List<TipoIdentificacion> TiposIdentificacion { get; set; } = new List<TipoIdentificacion>();

        [BindProperty]
        public string Identificacion { get; set; } = string.Empty;

        [BindProperty]
        public int IdTipoIdentificacion { get; set; }

        [BindProperty]
        public string Nombre { get; set; } = string.Empty;

        [BindProperty]
        public string Apellido { get; set; } = string.Empty;

        [BindProperty]
        public string Correo { get; set; } = string.Empty;

        [BindProperty]
        public string? Contrasena { get; set; }

        [BindProperty]
        public int IdRol { get; set; }

        [BindProperty]
        public string Estado { get; set; } = "ACTIVO";

        [BindProperty]
        public string Accion { get; set; } = string.Empty;

        [BindProperty]
        public string? NuevaContrasena { get; set; }

        [BindProperty]
        public string? ConfirmarContrasena { get; set; }

        public async Task OnGetAsync()
        {
            await CargarDatos();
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
                    if (string.IsNullOrWhiteSpace(Contrasena))
                    {
                        TempData["Error"] = "La contrase�a es requerida.";
                        return RedirectToPage();
                    }

                    if (Contrasena.Length < 6)
                    {
                        TempData["Error"] = "La contrase�a debe tener al menos 6 caracteres.";
                        return RedirectToPage();
                    }

                    var nuevoFuncionario = new Funcionario
                    {
                        Identificacion = Identificacion,
                        IdTipoIdentificacion = IdTipoIdentificacion,
                        Nombre = Nombre,
                        Apellido = Apellido,
                        Correo = Correo,
                        ContrasenaHash = _funcionarioService.HashPassword(Contrasena),
                        IdRol = IdRol,
                        Estado = Estado
                    };

                    var resultado = await _funcionarioService.Crear(nuevoFuncionario, usuarioActual, ip, userAgent);

                    if (resultado > 0)
                    {
                        TempData["Mensaje"] = "Funcionario creado exitosamente.";
                    }
                    else
                    {
                        TempData["Error"] = "No se pudo crear el funcionario.";
                    }
                }
                else if (Accion == "Editar")
                {
                    var funcionarioActualizar = new Funcionario
                    {
                        Identificacion = Identificacion,
                        IdTipoIdentificacion = IdTipoIdentificacion,
                        Nombre = Nombre,
                        Apellido = Apellido,
                        Correo = Correo,
                        IdRol = IdRol,
                        Estado = Estado
                    };

                    var resultado = await _funcionarioService.Actualizar(funcionarioActualizar, usuarioActual, ip, userAgent);

                    if (resultado > 0)
                    {
                        TempData["Mensaje"] = "Funcionario actualizado exitosamente.";
                    }
                    else
                    {
                        TempData["Error"] = "No se pudo actualizar el funcionario.";
                    }
                }
                else if (Accion == "Eliminar")
                {
                    // Verificar si tiene relaciones
                    var tieneRelacion = await _funcionarioService.ExisteRelacion(Identificacion);
                    if (tieneRelacion)
                    {
                        TempData["Error"] = "No se puede eliminar un registro con datos relacionados.";
                    }
                    else
                    {
                        var resultado = await _funcionarioService.Eliminar(Identificacion, usuarioActual, ip, userAgent);

                        if (resultado > 0)
                        {
                            TempData["Mensaje"] = "Funcionario eliminado exitosamente.";
                        }
                        else
                        {
                            TempData["Error"] = "No se pudo eliminar el funcionario.";
                        }
                    }
                }
                else if (Accion == "CambiarClave")
                {
                    if (string.IsNullOrWhiteSpace(NuevaContrasena))
                    {
                        TempData["Error"] = "Debe ingresar una nueva contrase�a.";
                        return RedirectToPage();
                    }

                    if (NuevaContrasena.Length < 6)
                    {
                        TempData["Error"] = "La contrase�a debe tener al menos 6 caracteres.";
                        return RedirectToPage();
                    }

                    if (NuevaContrasena != ConfirmarContrasena)
                    {
                        TempData["Error"] = "Las contrase�as no coinciden.";
                        return RedirectToPage();
                    }

                    // Obtener funcionario actual
                    var funcionario = await _funcionarioService.ObtenerPorIdentificacion(Identificacion);

                    if (funcionario == null)
                    {
                        TempData["Error"] = "Funcionario no encontrado.";
                        return RedirectToPage();
                    }

                    // Actualizar contrase�a
                    funcionario.ContrasenaHash = _funcionarioService.HashPassword(NuevaContrasena);

                    var resultado = await _funcionarioService.Actualizar(funcionario, usuarioActual, ip, userAgent);

                    if (resultado > 0)
                    {
                        TempData["Mensaje"] = "Contrase�a actualizada exitosamente.";
                    }
                    else
                    {
                        TempData["Error"] = "No se pudo actualizar la contrase�a.";
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToPage();
        }

        private async Task CargarDatos()
        {
            try
            {
                var tareaFuncionarios = _funcionarioService.ObtenerTodos();
                var tareaRoles = _rolService.ObtenerActivos();
                var tareaTipos = _tipoIdentificacionService.ObtenerActivos();

                await Task.WhenAll(tareaFuncionarios, tareaRoles, tareaTipos);

                Funcionarios = (await tareaFuncionarios).ToList();
                RolesActivos = (await tareaRoles).ToList();
                TiposIdentificacion = (await tareaTipos).ToList();
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error al cargar datos: {ex.Message}";
                Funcionarios = new List<Funcionario>();
                RolesActivos = new List<Rol>();
                TiposIdentificacion = new List<TipoIdentificacion>();
            }
        }
    }
}