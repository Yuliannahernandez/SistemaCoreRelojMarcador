using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaRelojMarcador.Entities;

namespace SistemaRelojMarcador.Repository.Interfaces
{
    public interface IRolRepository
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