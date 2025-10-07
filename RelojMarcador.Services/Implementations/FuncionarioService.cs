using System.Security.Cryptography;
using System.Text;
using SistemaRelojMarcador.Entities;
using SistemaRelojMarcador.Repository.Interfaces;
using SistemaRelojMarcador.Services.Interfaces;

namespace SistemaRelojMarcador.Services.Implementations
{
    public class FuncionarioService : IFuncionarioService
    {
        private readonly IFuncionarioRepository _repository;

        public FuncionarioService(IFuncionarioRepository repository)
        {
            _repository = repository;
        }

        public async Task<Funcionario?> ObtenerPorIdentificacion(string identificacion)
        {
            return await _repository.ObtenerPorIdentificacion(identificacion);
        }

        public async Task<IEnumerable<Funcionario>> ObtenerTodos()
        {
            return await _repository.ObtenerTodos();
        }

        public async Task<int> Crear(Funcionario funcionario, string identificacionUsuarioActual, string? ipUsuario = null, string? userAgent = null)
        {
            return await _repository.Crear(funcionario, identificacionUsuarioActual, ipUsuario, userAgent);
        }

        public async Task<int> Actualizar(Funcionario funcionario, string identificacionUsuarioActual, string? ipUsuario = null, string? userAgent = null)
        {
            return await _repository.Actualizar(funcionario, identificacionUsuarioActual, ipUsuario, userAgent);
        }

        public async Task<int> Eliminar(string identificacion, string identificacionUsuarioActual, string? ipUsuario = null, string? userAgent = null)
        {
            return await _repository.Eliminar(identificacion, identificacionUsuarioActual, ipUsuario, userAgent);
        }

        public async Task<int> IncrementarIntentosLogin(string identificacion)
        {
            return await _repository.IncrementarIntentosLogin(identificacion);
        }

        public async Task<int> RestablecerIntentosLogin(string identificacion)
        {
            return await _repository.RestablecerIntentosLogin(identificacion);
        }

        public async Task<int> BloquearUsuario(string identificacion, string identificacionUsuarioActual, string? ipUsuario = null, string? userAgent = null)
        {
            return await _repository.BloquearUsuario(identificacion, identificacionUsuarioActual, ipUsuario, userAgent);
        }

        public async Task<int> ActualizarUltimoLogin(string identificacion)
        {
            return await _repository.ActualizarUltimoLogin(identificacion);
        }

        public async Task<bool> ExisteRelacion(string identificacion)
        {
            return await _repository.ExisteRelacion(identificacion);
        }

        public string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            StringBuilder builder = new StringBuilder();
            foreach (var b in bytes)
            {
                builder.Append(b.ToString("x2"));
            }
            return builder.ToString();
        }

        public Task<int> Crear(Funcionario funcionario)
        {
            throw new NotImplementedException();
        }

        public Task<int> Actualizar(Funcionario funcionario)
        {
            throw new NotImplementedException();
        }

        public Task<int> Eliminar(string identificacion)
        {
            throw new NotImplementedException();
        }

        public Task<int> BloquearUsuario(string identificacion)
        {
            throw new NotImplementedException();
        }

        public async Task<int> CambiarContrasena(string identificacion, string nuevaContrasena, string identificacionAdmin, string? ipUsuario = null, string? userAgent = null)
        {
            string hash = HashPassword(nuevaContrasena);
            return await _repository.CambiarContrasena(identificacion, hash, identificacionAdmin, ipUsuario, userAgent);
        }

        public async Task<int> RegistrarMarca(string identificacion, int idArea, string tipoMarca, string detalle, string ipOrigen)
        {
            return await _repository.RegistrarMarca(identificacion, idArea, tipoMarca, DateTime.Now.Date, DateTime.Now.TimeOfDay, detalle, ipOrigen);
        }

    }
}