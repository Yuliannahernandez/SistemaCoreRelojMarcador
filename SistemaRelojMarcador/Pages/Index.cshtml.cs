using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SistemaRelojMarcador.Pages
{
    
        public class IndexModel : PageModel
        {
            public IActionResult OnGet()
            {
                return RedirectToPage("/Login");
            }
        }
    }

