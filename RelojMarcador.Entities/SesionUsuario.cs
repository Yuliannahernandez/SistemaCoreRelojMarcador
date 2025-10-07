using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaRelojMarcador.Entities
{
    public class SesionUsuario
    {
        public string IdSesion { get; set; } = string.Empty;
        public string IdentificacionFuncionario { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; }
        public DateTime FechaUltimoAcceso { get; set; }
        public string IpSesion { get; set; } = string.Empty;
        public string UserAgent { get; set; } = string.Empty;
        public bool Activa { get; set; }
    }
}
