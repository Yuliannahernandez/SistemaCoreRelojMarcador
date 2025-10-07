using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaRelojMarcador.Entities.ViewModels;
using SistemaRelojMarcador.Services.Interfaces;

namespace SistemaRelojMarcador.Pages
{
    public class LoginModel : PageModel
    {
        private readonly IFuncionarioService _funcionarioService;
        private readonly ISesionService _sesionService;

        [BindProperty]
        public LoginViewModel LoginData { get; set; } = new();

        public string? ErrorMessage { get; set; }
        public string? InfoMessage { get; set; }

        public LoginModel(
            IFuncionarioService funcionarioService,
            ISesionService sesionService)
        {
            _funcionarioService = funcionarioService;
            _sesionService = sesionService;
        }

        public IActionResult OnGet()
        {
            var identificacion = HttpContext.Session.GetString("UsuarioIdentificacion");
            if (!string.IsNullOrEmpty(identificacion))
            {
                return RedirectToPage("/Dashboard");
            }

            var sessionError = HttpContext.Session.GetString("ErrorMessage");
            if (!string.IsNullOrEmpty(sessionError))
            {
                InfoMessage = sessionError;
                HttpContext.Session.Remove("ErrorMessage");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    ErrorMessage = "Usuario y/o contraseña incorrectos.";
                    return Page();
                }

                var funcionario = await _funcionarioService.ObtenerPorIdentificacion(LoginData.Usuario);

                if (funcionario == null)
                {
                    ErrorMessage = "Usuario y/o contraseña incorrectos.";
                    return Page();
                }

                if (funcionario.Bloqueado)
                {
                    ErrorMessage = " ";
                    return Page();
                }

                if (funcionario.Estado != "ACTIVO")
                {
                    ErrorMessage = " ";
                    return Page();
                }

                // Obtener datos para la bitácora 
                string ipUsuario = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Desconocida";
                string userAgent = HttpContext.Request.Headers["User-Agent"].ToString();

                string passwordHash = _funcionarioService.HashPassword(LoginData.Contrasena);
                if (funcionario.ContrasenaHash != passwordHash)
                {
                    int intentosActuales = await _funcionarioService.IncrementarIntentosLogin(funcionario.Identificacion);
                    int intentosRestantes = 3 - intentosActuales;

                    if (intentosRestantes <= 0)
                    {
                        await _funcionarioService.BloquearUsuario(funcionario.Identificacion, funcionario.Identificacion, ipUsuario, userAgent);
                        ErrorMessage = "Usuario bloqueado por múltiples intentos fallidos.";
                    }
                    else
                    {
                        ErrorMessage = $"Usuario y/o contraseña incorrectos. Intentos restantes: {intentosRestantes}";
                    }

                    return Page();
                }

                await _funcionarioService.RestablecerIntentosLogin(funcionario.Identificacion);
                await _funcionarioService.ActualizarUltimoLogin(funcionario.Identificacion);

                HttpContext.Session.SetString("UsuarioIdentificacion", funcionario.Identificacion);
                HttpContext.Session.SetString("UsuarioNombre", $"{funcionario.Nombre} {funcionario.Apellido}");
                HttpContext.Session.SetString("UsuarioRol", funcionario.IdRol.ToString());
                HttpContext.Session.SetString("UsuarioAvatar", funcionario.Avatar ?? "default-avatar.png");
                await _sesionService.CrearSesion(funcionario.Identificacion, HttpContext.Session.Id, ipUsuario, userAgent);

                return RedirectToPage("/Dashboard");
            }
            catch (Exception)
            {
                ErrorMessage = "Ocurrió un error al procesar su solicitud. Intente nuevamente.";
                return Page();
            }
        }
    }
}