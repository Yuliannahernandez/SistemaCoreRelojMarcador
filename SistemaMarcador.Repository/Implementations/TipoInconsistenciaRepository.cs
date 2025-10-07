using Dapper;
using MySql.Data.MySqlClient;
using RelojMarcador.Repository.Interfaces;
using SistemaRelojMarcador.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RelojMarcador.Repository.Implementations
{
    public class TipoInconsistenciaRepository : ITipoInconsistenciaRepository
    {
        private readonly string _connectionString;

        public TipoInconsistenciaRepository(string connectionString)
        {
            _connectionString = connectionString;
        }
        private IDbConnection GetConnection()
        {
            return new MySqlConnection(_connectionString);
        }

        public async Task<TipoInconsistencia?> ObtenerPorId(int idTipo)
        {
            using var connection = GetConnection();
            var query = @"
                SELECT 
                    id_tipo_inconsistencia AS IdTipoInconsistencia,
                    nombre_tipo AS NombreTipo, 
                    descripcion AS Descripcion,
                    fecha_creacion AS FechaCreacion,
                    fecha_modificacion AS FechaModificacion,
                    estado AS Estado
                FROM tipos_inconsistencia 
                WHERE id_tipo_inconsistencia = @IdTipo";

            return await connection.QueryFirstOrDefaultAsync<TipoInconsistencia>(query, new { IdTipo = idTipo });
        }

        public async Task<IEnumerable<TipoInconsistencia>> ObtenerTodos()
        {
            using var connection = GetConnection();
            var query = @"
                SELECT 
                    id_tipo_inconsistencia AS IdTipoInconsistencia,
                    nombre_tipo AS NombreTipo, 
                    descripcion AS Descripcion,
                    fecha_creacion AS FechaCreacion,
                    fecha_modificacion AS FechaModificacion,
                    estado AS Estado
                FROM tipos_inconsistencia 
                ";

            return await connection.QueryAsync<TipoInconsistencia>(query);
        }

        public async Task<IEnumerable<TipoInconsistencia>> ObtenerActivos()
        {
            using var connection = GetConnection();
            var query = @"
                SELECT 
                    id_tipo_inconsistencia AS IdTipoInconsistencia,
                    nombre_tipo AS NombreTipo, 
                    descripcion AS Descripcion,
                    fecha_creacion AS FechaCreacion,
                    fecha_modificacion AS FechaModificacion,
                    estado AS Estado
                FROM tipos_inconsistencia 
                WHERE estado = 'ACTIVO'
                ORDER BY nombre_tipo";

            return await connection.QueryAsync<TipoInconsistencia>(query);
        }

        public async Task<int> Crear(TipoInconsistencia tipo)
        {
            using var connection = GetConnection();
            var query = @"
                INSERT INTO tipos_inconsistencia (nombre_tipo, descripcion)
                VALUES (@NombreTipo, @Descripcion);
                SELECT LAST_INSERT_ID();";

            return await connection.ExecuteScalarAsync<int>(query, tipo);
        }

        public async Task<int> Actualizar(TipoInconsistencia tipo)
        {
            using var connection = GetConnection();
            var query = @"
                UPDATE tipos_inconsistencia 
                SET nombre_tipo = @NombreTipo, 
                    descripcion = @Descripcion,
                    fecha_modificacion = CURRENT_TIMESTAMP
                WHERE id_tipo_inconsistencia = @IdTipoInconsistencia";

            return await connection.ExecuteAsync(query, tipo);
        }

        public async Task<int> Eliminar(int idTipo)
        {
            using var connection = GetConnection();

            // Primero verificar si existe relación
            var existeRelacion = await ExisteRelacion(idTipo);
            if (existeRelacion)
            {
                throw new InvalidOperationException("No se puede eliminar un registro con datos relacionados.");
            }

            var query = "DELETE FROM tipos_inconsistencia WHERE id_tipo_inconsistencia = @IdTipo";
            return await connection.ExecuteAsync(query, new { IdTipo = idTipo });
        }

        public async Task<bool> ExisteRelacion(int idTipo)
        {
            using var connection = GetConnection();
            var query = @"
                        SELECT COUNT(*) 
                        FROM inconsistencias 
                        WHERE id_tipo_inconsistencia = @IdTipo";

            var count = await connection.ExecuteScalarAsync<int>(query, new { IdTipo = idTipo });
            return count > 0;
        }
    }
}
