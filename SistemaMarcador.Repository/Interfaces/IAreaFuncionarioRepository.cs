using System.Collections.Generic;
using System.Threading.Tasks;
using RelojMarcador.Entities;

namespace RelojMarcador.Repository.Interfaces
{
    public interface IAreaFuncionarioRepository
    {
        Task<List<FuncionarioArea>> GetByFuncionarioAsync(string identificacionFuncionario);
        Task Insert(FuncionarioArea fa);
        Task Delete(int idFuncionarioArea);
        Task<bool> TieneDatosRelacionados(int idFuncionarioArea);
        Task<string> GetIdentificacionByFuncionario(int idFuncionarioArea);
        Task<List<FuncionarioArea>> ObtenerPorAreaAsync(int idArea);


        

    }
}
