using SistemaRelojMarcador.Entities;
using RelojMarcador.Repository.Interfaces;
using RelojMarcador.Services.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RelojMarcador.Services.Implementations
{
    public class AreaService : IAreaService
    {
        private readonly IAreaRepository _repository;

        public AreaService(IAreaRepository repository)
        {
            _repository = repository;
        }

        // Aquí usamos el método síncrono del repositorio y lo envolvemos en Task
        public Task<List<Area>> ObtenerTodas()
        {
            var lista = _repository.GetAreas();
            return Task.FromResult(lista);
        }

        public List<Area> GetAreas() => _repository.GetAreas();

        public Area? GetAreaById(int id) => _repository.GetAreaById(id);

        public void InsertArea(Area area) => _repository.InsertArea(area);

        public void UpdateArea(Area area) => _repository.UpdateArea(area);

        public void DeleteArea(int id) => _repository.DeleteArea(id);
    }
}
