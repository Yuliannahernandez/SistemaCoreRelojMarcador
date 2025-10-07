using SistemaRelojMarcador.Entities;
using SistemaRelojMarcador.Repository.Interfaces;
using SistemaRelojMarcador.Services.Interfaces;

namespace SistemaRelojMarcador.Services.Implementations
{
    public class SesionService : ISesionService
    {
        private readonly ISesionRepository _repository;

        public SesionService(ISesionRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> CrearSesion(string identificacion, string idSesion, string ip, string userAgent)
        {
            return await _repository.CrearSesion(identificacion, idSesion, ip, userAgent);
        }

        public async Task<int> CerrarSesion(string idSesion)
        {
            return await _repository.CerrarSesion(idSesion);
        }

        public async Task<int> LimpiarSesionesExpiradas()
        {
            return await _repository.LimpiarSesionesExpiradas();
        }

        public async Task<SesionUsuario?> ObtenerSesionActiva(string idSesion)
        {
            return await _repository.ObtenerSesionActiva(idSesion);
        }
    }
}
