using System.Collections.Generic;
using System.Threading.Tasks;
using RelojMarcador.Entities;

namespace RelojMarcador.Services.Interfaces
{
    public interface IHorarioService
    {
        Task<List<DetalleHorario>> ObtenerDetalleHorariosAsync(int idHorario);
        Task<List<Horario>> ObtenerHorariosPorFuncionarioAsync(string identificacion);
        Task<bool> CrearHorarioAsync(Horario horario);
        Task<bool> EliminarHorarioAsync(int idHorario);
        Task EliminarDetalleHorarioAsync(int idDetalleHorario);
    }
}
