using SistemaRelojMarcador.Entities;
using SistemaRelojMarcador.Repository.Interfaces;
using SistemaRelojMarcador.Services.Interfaces;

namespace SistemaRelojMarcador.Services.Implementations
{
    public class TipoIdentificacionService : ITipoIdentificacionService
    {
        private readonly ITipoIdentificacionRepository _repository;

        public TipoIdentificacionService(ITipoIdentificacionRepository repository)
        {
            _repository = repository;
        }

        public async Task<TipoIdentificacion?> ObtenerPorId(int idTipo)
        {
            return await _repository.ObtenerPorId(idTipo);
        }

        public async Task<IEnumerable<TipoIdentificacion>> ObtenerTodos()
        {
            return await _repository.ObtenerTodos();
        }

        public async Task<IEnumerable<TipoIdentificacion>> ObtenerActivos()
        {
            return await _repository.ObtenerActivos();
        }

        // CAMBIADO: Ahora recibe el parámetro usuario
        public async Task<int> Crear(TipoIdentificacion tipo, string usuario)
        {
            if (string.IsNullOrEmpty(tipo.Estado))
            {
                tipo.Estado = "ACTIVO";
            }

            var resultado = await _repository.Crear(tipo);

            // Aquí puedes agregar auditoría más adelante
            Console.WriteLine($"Usuario {usuario} creó tipo: {tipo.NombreTipo}");

            return resultado;
        }

        // CAMBIADO: Ahora recibe el parámetro usuario
        public async Task<int> Actualizar(TipoIdentificacion tipo, string usuario)
        {
            var resultado = await _repository.Actualizar(tipo);

            // Aquí puedes agregar auditoría más adelante
            Console.WriteLine($"Usuario {usuario} actualizó tipo ID: {tipo.IdTipoIdentificacion}");

            return resultado;
        }

        // CAMBIADO: Ahora recibe el parámetro usuario
        public async Task<int> Eliminar(int idTipo, string usuario)
        {
            // Verificar si existe relación antes de eliminar
            var existeRelacion = await _repository.ExisteRelacion(idTipo);
            if (existeRelacion)
            {
                throw new InvalidOperationException(
                    "No se puede eliminar el tipo de identificación porque está siendo utilizado por uno o más empleados"
                );
            }

            var resultado = await _repository.Eliminar(idTipo);

            // Aquí puedes agregar auditoría más adelante
            Console.WriteLine($"Usuario {usuario} eliminó tipo ID: {idTipo}");

            return resultado;
        }

        public async Task<bool> ExisteRelacion(int idTipo)
        {
            return await _repository.ExisteRelacion(idTipo);
        }
    }
}