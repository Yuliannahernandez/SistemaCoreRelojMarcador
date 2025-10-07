using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RelojMarcador.Entities
{
    public class DetalleHorario
    {
        public int IdDetalleHorario { get; set; }
        public int IdHorario { get; set; }
        public string DiaSemana { get; set; } // ENUM en DB
        public string HoraIngreso { get; set; }
        public string HoraSalida { get; set; }
        public int MinutosGracia { get; set; }
    }

}
