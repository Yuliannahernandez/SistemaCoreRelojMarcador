using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaRelojMarcador.Entities
{
    public class TipoInconsistencia
    {
        public int IdTipoInconsistencia { get; set; }
        public string NombreTipo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaModificacion { get; set; }
        public string Estado { get; set; } = string.Empty;
    }
}
