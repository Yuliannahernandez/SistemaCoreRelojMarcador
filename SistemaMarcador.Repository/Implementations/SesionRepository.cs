using System.Data;
using Dapper;
using MySql.Data.MySqlClient;
using SistemaRelojMarcador.Entities;
using SistemaRelojMarcador.Repository.Interfaces;

namespace SistemaRelojMarcador.Repository.Implementations
{
    public class SesionRepository : ISesionRepository
    {
        private readonly string _connectionString;

        public SesionRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private IDbConnection GetConnection()
        {
            return new MySqlConnection(_connectionString);
        }

        public async Task<int> CrearSesion(string identificacion, string idSesion, string ip, string userAgent)
        {
            using var connection = GetConnection();
            var query = @"
                INSERT INTO sesiones_usuario 
                (id_sesion, identificacion_funcionario, ip_sesion, user_agent, activa)
                VALUES 
                (@IdSesion, @Identificacion, @Ip, @UserAgent, TRUE)";

            return await connection.ExecuteAsync(query, new
            {
                IdSesion = idSesion,
                Identificacion = identificacion,
                Ip = ip,
                UserAgent = userAgent
            });
        }

        public async Task<int> CerrarSesion(string idSesion)
        {
            using var connection = GetConnection();
            var query = @"
                UPDATE sesiones_usuario 
                SET activa = FALSE 
                WHERE id_sesion = @IdSesion";

            return await connection.ExecuteAsync(query, new { IdSesion = idSesion });
        }

        public async Task<int> LimpiarSesionesExpiradas()
        {
            using var connection = GetConnection();
            var query = "CALL LimpiarSesionesExpiradas()";
            return await connection.ExecuteAsync(query);
        }

        public async Task<SesionUsuario?> ObtenerSesionActiva(string idSesion)
        {
            using var connection = GetConnection();
            var query = @"
                SELECT * FROM sesiones_usuario 
                WHERE id_sesion = @IdSesion AND activa = TRUE";

            return await connection.QueryFirstOrDefaultAsync<SesionUsuario>(query, new { IdSesion = idSesion });
        }
    }
}
