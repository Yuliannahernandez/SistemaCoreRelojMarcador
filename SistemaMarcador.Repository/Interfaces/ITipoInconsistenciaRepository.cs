using SistemaRelojMarcador.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RelojMarcador.Repository.Interfaces
{
    public interface ITipoInconsistenciaRepository
    {
        Task<TipoInconsistencia?> ObtenerPorId(int idTipo);
        Task<IEnumerable<TipoInconsistencia>> ObtenerTodos();
        Task<IEnumerable<TipoInconsistencia>> ObtenerActivos();
        Task<int> Crear(TipoInconsistencia tipo);
        Task<int> Actualizar(TipoInconsistencia tipo);
        Task<int> Eliminar(int idTipo);
        Task<bool> ExisteRelacion(int idTipo);
    }
}
