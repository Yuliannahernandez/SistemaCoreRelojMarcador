using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaRelojMarcador.Services.Interfaces;

namespace SistemaRelojMarcador.Pages
{
    public class LogoutModel : PageModel
    {
       
            private readonly ISesionService _sesionService;

            public LogoutModel(ISesionService sesionService)
            {
                _sesionService = sesionService;
            }

            public async Task<IActionResult> OnGetAsync()
            {
                var identificacion = HttpContext.Session.GetString("UsuarioIdentificacion");

                if (!string.IsNullOrEmpty(identificacion))
                {
                    await _sesionService.CerrarSesion(HttpContext.Session.Id);
                }

                HttpContext.Session.Clear();
                return RedirectToPage("/Login");
            }
        }
    }

