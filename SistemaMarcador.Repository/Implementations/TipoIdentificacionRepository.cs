using System.Data;
using Dapper;
using MySql.Data.MySqlClient;
using SistemaRelojMarcador.Entities;
using SistemaRelojMarcador.Repository.Interfaces;

namespace SistemaRelojMarcador.Repository.Implementations
{
    public class TipoIdentificacionRepository : ITipoIdentificacionRepository
    {
        private readonly string _connectionString;

        public TipoIdentificacionRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private IDbConnection GetConnection()
        {
            return new MySqlConnection(_connectionString);
        }

        public async Task<TipoIdentificacion?> ObtenerPorId(int idTipo)
        {
            using var connection = GetConnection();
            var query = @"
                SELECT 
                    id_tipo_identificacion AS IdTipoIdentificacion,
                    nombre_tipo AS NombreTipo,
                    descripcion AS Descripcion,
                    fecha_creacion AS FechaCreacion,
                    fecha_modificacion AS FechaModificacion,
                    estado AS Estado
                FROM tipos_identificacion 
                WHERE id_tipo_identificacion = @IdTipo";
            return await connection.QueryFirstOrDefaultAsync<TipoIdentificacion>(query, new { IdTipo = idTipo });
        }

        public async Task<IEnumerable<TipoIdentificacion>> ObtenerTodos()
        {
            using var connection = GetConnection();
            var query = @"
                SELECT 
                    id_tipo_identificacion AS IdTipoIdentificacion,
                    nombre_tipo AS NombreTipo,
                    descripcion AS Descripcion,
                    fecha_creacion AS FechaCreacion,
                    fecha_modificacion AS FechaModificacion,
                    estado AS Estado
                FROM tipos_identificacion 
                ORDER BY nombre_tipo";
            return await connection.QueryAsync<TipoIdentificacion>(query);
        }

        public async Task<IEnumerable<TipoIdentificacion>> ObtenerActivos()
        {
            using var connection = GetConnection();
            var query = @"
                SELECT 
                    id_tipo_identificacion AS IdTipoIdentificacion,
                    nombre_tipo AS NombreTipo,
                    descripcion AS Descripcion,
                    fecha_creacion AS FechaCreacion,
                    fecha_modificacion AS FechaModificacion,
                    estado AS Estado
                FROM tipos_identificacion 
                WHERE estado = 'ACTIVO' 
                ORDER BY nombre_tipo";
            return await connection.QueryAsync<TipoIdentificacion>(query);
        }

       
        public async Task<int> Crear(TipoIdentificacion tipo)
        {
            using var connection = GetConnection();
            var query = @"
                INSERT INTO tipos_identificacion (nombre_tipo, descripcion, estado)
                VALUES (@NombreTipo, @Descripcion, @Estado)";
            return await connection.ExecuteAsync(query, tipo);
        }

        public async Task<int> Actualizar(TipoIdentificacion tipo)
        {
            using var connection = GetConnection();
            var query = @"
                UPDATE tipos_identificacion 
                SET nombre_tipo = @NombreTipo, 
                    descripcion = @Descripcion, 
                    estado = @Estado
                WHERE id_tipo_identificacion = @IdTipoIdentificacion";
            return await connection.ExecuteAsync(query, tipo);
        }

        public async Task<int> Eliminar(int idTipo)
        {
            using var connection = GetConnection();
            var query = "DELETE FROM tipos_identificacion WHERE id_tipo_identificacion = @IdTipo";
            return await connection.ExecuteAsync(query, new { IdTipo = idTipo });
        }

        public async Task<bool> ExisteRelacion(int idTipo)
        {
            using var connection = GetConnection();
            var query = "SELECT COUNT(*) FROM funcionarios WHERE id_tipo_identificacion = @IdTipo";
            var count = await connection.ExecuteScalarAsync<int>(query, new { IdTipo = idTipo });
            return count > 0;
        }
    }
}