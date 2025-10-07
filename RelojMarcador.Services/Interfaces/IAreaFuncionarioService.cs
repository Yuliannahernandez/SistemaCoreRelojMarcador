using RelojMarcador.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RelojMarcador.Services.Interfaces
{
    public interface IAreaFuncionarioService
    {
        // Devuelve Task<List<...>> en lugar de List<...>
        Task<List<FuncionarioArea>> GetByFuncionarioAsync(string identificacionFuncionario);

        // Devuelve Task en lugar de void
        Task AsignarAreaAsync(string identificacionFuncionario, int idArea);

        // Devuelve Task<bool> en lugar de bool
        Task<bool> EliminarAreaAsync(int idFuncionarioArea);
    }
}

