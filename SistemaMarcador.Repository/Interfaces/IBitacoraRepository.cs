using RelojMarcador.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RelojMarcador.Repository.Interfaces
{
    public interface IBitacoraRepository
    {
        Task<int> RegistrarAccionAsync(Bitacora bitacora);
    }
}
