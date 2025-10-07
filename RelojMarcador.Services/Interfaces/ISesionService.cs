using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaRelojMarcador.Entities;

namespace SistemaRelojMarcador.Services.Interfaces
{
    public interface ISesionService
    {
        Task<int> CrearSesion(string identificacion, string idSesion, string ip, string userAgent);
        Task<int> CerrarSesion(string idSesion);
        Task<int> LimpiarSesionesExpiradas();
        Task<SesionUsuario?> ObtenerSesionActiva(string idSesion);
    }
}
