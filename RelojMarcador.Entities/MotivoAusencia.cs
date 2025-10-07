using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaRelojMarcador.Entities
{
    public class MotivoAusencia
    {
        public int IdMotivo { get; set; }
        public string NombreMotivo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaModificacion { get; set; }
        public string Estado { get; set; } = string.Empty;
    }
}
