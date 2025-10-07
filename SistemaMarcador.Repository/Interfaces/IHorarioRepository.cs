using System.Collections.Generic;
using System.Threading.Tasks;
using RelojMarcador.Entities;

namespace RelojMarcador.Repository.Interfaces
{
    public interface IHorarioRepository
    {
        Task<List<Horario>> ObtenerHorariosPorFuncionarioAsync(string identificacion);
        Task<List<DetalleHorario>> ObtenerDetalleHorariosAsync(int idHorario);
        Task<int> CrearHorarioAsync(Horario horario);
        Task InsertarDetalleHorarioAsync(DetalleHorario detalle);
        Task EliminarDetalleHorarioAsync(int idDetalleHorario);
        Task EliminarHorarioAsync(int idHorario);
    }
}
