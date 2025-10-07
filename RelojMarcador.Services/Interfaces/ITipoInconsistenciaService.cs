using SistemaRelojMarcador.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RelojMarcador.Services.Interfaces
{
    public interface ITipoInconsistenciaService
    {
        Task<TipoInconsistencia?> ObtenerPorId(int idTipo);
        Task<IEnumerable<TipoInconsistencia>> ObtenerTodos();
        Task<IEnumerable<TipoInconsistencia>> ObtenerActivos();
        Task<int> Crear(TipoInconsistencia tipo, string identificacionUsuario);
        Task<int> Actualizar(TipoInconsistencia tipo, string identificacionUsuario);
        Task<int> Eliminar(int idTipo, string identificacionUsuario);
        Task<bool> ExisteRelacion(int idTipo);
    }
}
