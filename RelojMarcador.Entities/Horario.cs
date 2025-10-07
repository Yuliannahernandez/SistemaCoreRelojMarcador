using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RelojMarcador.Entities
{
    public class Horario
    {
        public int IdHorario { get; set; }
        public string IdentificacionFuncionario { get; set; } = string.Empty;
        public int IdArea { get; set; }
        public string NombreHorario { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; }
        public string Estado { get; set; } = "ACTIVO";

        
        public string NombreArea { get; set; } = string.Empty;
        public List<DetalleHorario> Detalles { get; set; } = new();
    }
}
