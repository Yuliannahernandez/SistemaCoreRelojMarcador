using SistemaRelojMarcador.Entities;

namespace SistemaRelojMarcador.Services.Interfaces
{
    public interface IRolService
    {
        Task<Rol?> ObtenerPorId(int idRol);
        Task<IEnumerable<Rol>> ObtenerTodos();
        Task<IEnumerable<Rol>> ObtenerActivos();
        Task<int> Crear(Rol rol, string identificacionUsuarioActual, string? ipUsuario = null, string? userAgent = null);
        Task<int> Actualizar(Rol rol, string identificacionUsuarioActual, string? ipUsuario = null, string? userAgent = null);
        Task<int> Eliminar(int idRol, string identificacionUsuarioActual, string? ipUsuario = null, string? userAgent = null);
        Task<bool> ExisteRelacion(int idRol);
    }
}