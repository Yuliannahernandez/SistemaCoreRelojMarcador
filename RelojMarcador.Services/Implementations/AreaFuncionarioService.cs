using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RelojMarcador.Entities;
using RelojMarcador.Repository.Interfaces;
using RelojMarcador.Services.Interfaces;

namespace RelojMarcador.Services.Implementations
{
    public class AreaFuncionarioService : IAreaFuncionarioService
    {
        private readonly IAreaFuncionarioRepository _repository;

        public AreaFuncionarioService(IAreaFuncionarioRepository repository)
        {
            _repository = repository;
        }

        // Devuelve todas las áreas asignadas a un funcionario (Async)
        public async Task<List<FuncionarioArea>> GetByFuncionarioAsync(string identificacionFuncionario)
        {
            return await _repository.GetByFuncionarioAsync(identificacionFuncionario);
        }

        public async Task AsignarAreaAsync(string identificacionFuncionario, int idArea)
        {
            var nuevaAsignacion = new FuncionarioArea
            {
                IdArea = idArea,
                IdentificacionFuncionario = identificacionFuncionario,
                FechaAsignacion = DateTime.Now,
                Estado = "ACTIVO"
            };

            await _repository.Insert(nuevaAsignacion);
        }

        public async Task<bool> EliminarAreaAsync(int idFuncionarioArea)
        {
            if (await _repository.TieneDatosRelacionados(idFuncionarioArea))
            {
                return false;
            }

            await _repository.Delete(idFuncionarioArea);
            return true;
        }
    }
}
