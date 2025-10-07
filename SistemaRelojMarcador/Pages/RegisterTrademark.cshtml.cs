using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaRelojMarcador.Repository.Interfaces;
using SistemaRelojMarcador.Services.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace SistemaRelojMarcador.Pages
{
  
    public class RegisterTrademarkModel : PageModel
    {
        private readonly IFuncionarioRepository _funcionarioRepository;
        private readonly IFuncionarioService _funcionarioService;

        public RegisterTrademarkModel(IFuncionarioRepository funcionarioRepository, IFuncionarioService funcionarioService)
        {
            _funcionarioRepository = funcionarioRepository;
            _funcionarioService = funcionarioService;
        }

        [BindProperty]
        public MarcaInputModel MarcaData { get; set; }

        public List<SelectListItem> Areas { get; set; } = new();

        public string ResultMessage { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            Areas = new List<SelectListItem>(); // Vac�o hasta que el usuario se autentique
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Verificar credenciales y obtener �reas activas del usuario
            var areas = await _funcionarioRepository.ObtenerAreasPorFuncionario(MarcaData.Usuario, MarcaData.Contrasena);

            if (areas == null || !areas.Any(a => a.IdArea.ToString() == MarcaData.AreaId))
            {
                ModelState.AddModelError("", "Credenciales inv�lidas o �rea no permitida.");
                return Page();
            }

            int idArea = int.Parse(MarcaData.AreaId);
            string tipo = MarcaData.TipoMarca.ToUpper();
            string detalle = MarcaData.Detalle;
            string ip = HttpContext.Connection.RemoteIpAddress?.ToString();

            int resultado = await _funcionarioService.RegistrarMarca(MarcaData.Usuario, idArea, tipo, detalle, ip);

            if (resultado > 0)
            {
                var horaServidor = DateTime.Now.ToString("HH:mm:ss");
                ResultMessage = $"Marca registrada correctamente a las {horaServidor} como {tipo}.";
            }
            else
            {
                ModelState.AddModelError("", "Error al registrar la marca.");
            }

            return Page();
        }

        public async Task<JsonResult> OnGetObtenerAsync(string usuario, string contrasena)
        {
            try
            {
                if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(contrasena))
                {
                    return new JsonResult(new
                    {
                        exito = false,
                        mensaje = "Usuario y contrase�a son requeridos.",
                        areas = new List<object>()
                    });
                }

                var areas = await _funcionarioRepository.ObtenerAreasPorFuncionario(usuario, contrasena);

                if (areas == null || !areas.Any())
                {
                    return new JsonResult(new
                    {
                        exito = false,
                        mensaje = "Credenciales incorrectas o no tiene �reas asignadas.",
                        areas = new List<object>()
                    });
                }

                var areaItems = areas.Select(a => new
                {
                    value = a.IdArea.ToString(),
                    text = a.NombreArea
                }).ToList();

                return new JsonResult(new
                {
                    exito = true,
                    areas = areaItems
                });
            }
            catch (Exception ex)
            {
                // Log del error
                Console.WriteLine($"Error en OnGetObtenerAsync: {ex.Message}");
                return new JsonResult(new
                {
                    exito = false,
                    mensaje = "Error interno del servidor.",
                    areas = new List<object>()
                });
            }
        }


        public class MarcaInputModel
        {
            [Required]
            public string Usuario { get; set; }

            [Required]
            public string Contrasena { get; set; }

            [Required(ErrorMessage = "Seleccione un �rea.")]
            public string AreaId { get; set; }

            [MaxLength(100)]
            public string? Detalle { get; set; }


            [Required(ErrorMessage = "Seleccione si es entrada o salida.")]
            public string TipoMarca { get; set; }
        }
    }
}
