using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SistemaRelojMarcador.Pages
{
    public class DashboardModel : PageModel
    {
        public string? NombreUsuario { get; set; }
        public string? UsuarioRol { get; set; }

        public IActionResult OnGet()
        {
            // Verificar sesión
            var identificacion = HttpContext.Session.GetString("UsuarioIdentificacion");
            if (string.IsNullOrEmpty(identificacion))
            {
                HttpContext.Session.SetString("ErrorMessage",
                    "Por favor inicie sesión para utilizar el sistema");
                return RedirectToPage("/Login");
            }

            NombreUsuario = HttpContext.Session.GetString("UsuarioNombre");
            UsuarioRol = HttpContext.Session.GetString("UsuarioRol");

            // Redirigir según el rol
            if (UsuarioRol?.Trim() == "1")
            {
                // Es administrador, puede ver el dashboard
                return Page();
            }
            else
            {
                // No es administrador, redirigir a RegisterTrademark
                return RedirectToPage("/RegisterTrademark");
            }
        }
    }
}