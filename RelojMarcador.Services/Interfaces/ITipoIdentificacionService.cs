using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaRelojMarcador.Entities;

namespace SistemaRelojMarcador.Services.Interfaces
{
    public interface ITipoIdentificacionService
    {
        Task<TipoIdentificacion?> ObtenerPorId(int idTipo);
        Task<IEnumerable<TipoIdentificacion>> ObtenerTodos();
        Task<IEnumerable<TipoIdentificacion>> ObtenerActivos();

        // CAMBIADOS: Ahora reciben el parámetro usuario
        Task<int> Crear(TipoIdentificacion tipo, string usuario);
        Task<int> Actualizar(TipoIdentificacion tipo, string usuario);
        Task<int> Eliminar(int idTipo, string usuario);

        Task<bool> ExisteRelacion(int idTipo);
    }
}
