using SistemaRelojMarcador.Entities;
using SistemaRelojMarcador.Repository.Interfaces;
using SistemaRelojMarcador.Services.Interfaces;

namespace SistemaRelojMarcador.Services.Implementations
{
    public class RolService : IRolService
    {
        private readonly IRolRepository _repository;

        public RolService(IRolRepository repository)
        {
            _repository = repository;
        }

        public async Task<Rol?> ObtenerPorId(int idRol)
        {
            return await _repository.ObtenerPorId(idRol);
        }

        public async Task<IEnumerable<Rol>> ObtenerTodos()
        {
            return await _repository.ObtenerTodos();
        }

        public async Task<IEnumerable<Rol>> ObtenerActivos()
        {
            return await _repository.ObtenerActivos();
        }

        public async Task<int> Crear(Rol rol, string identificacionUsuarioActual, string? ipUsuario = null, string? userAgent = null)
        {
            return await _repository.Crear(rol, identificacionUsuarioActual, ipUsuario, userAgent);
        }

        public async Task<int> Actualizar(Rol rol, string identificacionUsuarioActual, string? ipUsuario = null, string? userAgent = null)
        {
            return await _repository.Actualizar(rol, identificacionUsuarioActual, ipUsuario, userAgent);
        }

        public async Task<int> Eliminar(int idRol, string identificacionUsuarioActual, string? ipUsuario = null, string? userAgent = null)
        {
            return await _repository.Eliminar(idRol, identificacionUsuarioActual, ipUsuario, userAgent);
        }

        public async Task<bool> ExisteRelacion(int idRol)
        {
            return await _repository.ExisteRelacion(idRol);
        }

        public Task<int> Crear(Rol rol)
        {
            throw new NotImplementedException();
        }

        public Task<int> Actualizar(Rol rol)
        {
            throw new NotImplementedException();
        }

        public Task<int> Eliminar(int idRol)
        {
            throw new NotImplementedException();
        }
    }
}