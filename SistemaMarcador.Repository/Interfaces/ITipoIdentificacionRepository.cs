using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaRelojMarcador.Entities;

namespace SistemaRelojMarcador.Repository.Interfaces
{
    public interface ITipoIdentificacionRepository
    {
        Task<TipoIdentificacion?> ObtenerPorId(int idTipo);
        Task<IEnumerable<TipoIdentificacion>> ObtenerTodos();
        Task<IEnumerable<TipoIdentificacion>> ObtenerActivos();
        Task<int> Crear(TipoIdentificacion tipo);
        Task<int> Actualizar(TipoIdentificacion tipo);
        Task<int> Eliminar(int idTipo);
        Task<bool> ExisteRelacion(int idTipo);
    }
}
