using SistemaRelojMarcador.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RelojMarcador.Services.Interfaces
{
    public interface IMotivoAusenciaService
    {
        Task<MotivoAusencia?> ObtenerPorId(int idMotivo);
        Task<IEnumerable<MotivoAusencia>> ObtenerTodos();
        Task<IEnumerable<MotivoAusencia>> ObtenerActivos();
        Task<int> Crear(MotivoAusencia motivo, string identificacionUsuario);
        Task<int> Actualizar(MotivoAusencia motivo, string identificacionUsuario);
        Task<int> Eliminar(int idMotivo, string identificacionUsuario);
        Task<bool> ExisteRelacion(int idMotivo);
    }
}
