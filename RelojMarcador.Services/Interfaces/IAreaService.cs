using SistemaRelojMarcador.Entities;
using System.Collections.Generic;

namespace RelojMarcador.Services.Interfaces
{
    public interface IAreaService
    {
        Task<List<Area>> ObtenerTodas();
        List<Area> GetAreas();
        Area? GetAreaById(int id);
        void InsertArea(Area area);
        void UpdateArea(Area area);
        void DeleteArea(int id);
    }
}
