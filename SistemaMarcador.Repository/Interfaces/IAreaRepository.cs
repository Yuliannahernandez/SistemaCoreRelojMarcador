using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaRelojMarcador.Entities;
using System.Collections.Generic;

namespace RelojMarcador.Repository.Interfaces
{
    public interface IAreaRepository
    {
        List<Area> GetAreas();
        Area? GetAreaById(int idArea);
        void InsertArea(Area area);
        void UpdateArea(Area area);
        void DeleteArea(int idArea);
    }
}
