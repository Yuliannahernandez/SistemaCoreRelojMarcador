using SistemaRelojMarcador.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RelojMarcador.Repository.Interfaces
{
    public interface IMotivoAusenciaRepository
    {
        Task<MotivoAusencia?> ObtenerPorId(int idMotivo);
        Task<IEnumerable<MotivoAusencia>> ObtenerTodos();
        Task<IEnumerable<MotivoAusencia>> ObtenerActivos();
        Task<int> Crear(MotivoAusencia motivo);
        Task<int> Actualizar(MotivoAusencia motivo);
        Task<int> Eliminar(int idMotivo);
        Task<bool> ExisteRelacion(int idMotivo);
    }
}
