using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RelojMarcador.Entities
{
    public class FuncionarioArea
    {
        public int IdFuncionarioArea { get; set; }
        public string IdentificacionFuncionario { get; set; } = string.Empty;
        public int IdArea { get; set; }
        public DateTime FechaAsignacion { get; set; }
        public DateTime? FechaDesasignacion { get; set; }
        public string Estado { get; set; } = "ACTIVO";

        
        public string? NombreFuncionario { get; set; }
        public string? ApellidoFuncionario { get; set; }
        public string? NombreArea { get; set; }
    }
}
