using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaRelojMarcador.Entities
{
    public class Funcionario
    {
        public string Identificacion { get; set; } = string.Empty;
        public int IdTipoIdentificacion { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string ContrasenaHash { get; set; } = string.Empty;
        public int IdRol { get; set; }
        public string Estado { get; set; } = string.Empty;
        public int IntentosLogin { get; set; }
        public bool Bloqueado { get; set; }
        public DateTime? FechaUltimoLogin { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaModificacion { get; set; }
        public string? Avatar { get; set; }

        
        public string? NombreTipoIdentificacion { get; set; }
        public string? NombreRol { get; set; }
    }
}
