using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaRelojMarcador.Entities;

namespace SistemaRelojMarcador.Services.Interfaces
{
    public interface IFuncionarioService
    {
        Task<Funcionario?> ObtenerPorIdentificacion(string identificacion);
        Task<IEnumerable<Funcionario>> ObtenerTodos();
        Task<int> Crear(Funcionario funcionario, string identificacionUsuarioActual, string? ipUsuario = null, string? userAgent = null);
        Task<int> Actualizar(Funcionario funcionario, string identificacionUsuarioActual, string? ipUsuario = null, string? userAgent = null);
        Task<int> Eliminar(string identificacion, string identificacionUsuarioActual, string? ipUsuario = null, string? userAgent = null);
        Task<int> IncrementarIntentosLogin(string identificacion);
        Task<int> RestablecerIntentosLogin(string identificacion);
        Task<int> BloquearUsuario(string identificacion, string identificacionUsuarioActual, string? ipUsuario = null, string? userAgent = null);
        Task<int> ActualizarUltimoLogin(string identificacion);
        Task<bool> ExisteRelacion(string identificacion);
        string HashPassword(string password);

        Task<int> CambiarContrasena(string identificacion, string nuevaContrasena, string identificacionAdmin, string? ipUsuario = null, string? userAgent = null);
        Task<int> RegistrarMarca(string identificacion, int idArea, string tipoMarca, string detalle, string ipOrigen);
    }
}