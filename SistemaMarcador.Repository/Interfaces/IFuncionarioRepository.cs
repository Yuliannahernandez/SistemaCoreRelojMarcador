using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaRelojMarcador.Entities;

namespace SistemaRelojMarcador.Repository.Interfaces
{
    public interface IFuncionarioRepository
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

        Task<int> CambiarContrasena(string identificacion, string nuevaContrasenaHash, string identificacionAdmin, string? ipUsuario = null, string? userAgent = null);
        Task<IEnumerable<Area>> ObtenerAreasPorFuncionario(string identificacion, string contrasena);
        Task<int> RegistrarMarca(string identificacionFuncionario, int idArea, string tipoMarca, DateTime fecha, TimeSpan hora, string? detalle, string? ipOrigen);
    }
}