using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RelojMarcador.Entities
{
    public class Bitacora
    {
        public int IdBitacora { get; set; }
        public DateTime FechaAccion { get; set; }
        public string IdentificacionUsuario { get; set; } = string.Empty;
        public string Accion { get; set; } = string.Empty;
        public string DescripcionAccion { get; set; } = string.Empty;
    }
}
