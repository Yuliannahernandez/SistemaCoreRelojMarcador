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
    public class MotivoAusenciaRepository : IMotivoAusenciaRepository
    {
        private readonly string _connectionString;

        public MotivoAusenciaRepository(string connectionString)
        {
            _connectionString = connectionString;
        }
        private IDbConnection GetConnection()
        {
            return new MySqlConnection(_connectionString);
        }

        public async Task<MotivoAusencia?> ObtenerPorId(int idMotivo)
        {
            using var connection = GetConnection();
            var query = @"
                SELECT 
                    id_motivo AS IdMotivo,
                    nombre_motivo AS NombreMotivo, 
                    descripcion AS Descripcion,
                    fecha_creacion AS FechaCreacion,
                    fecha_modificacion AS FechaModificacion,
                    estado AS Estado
                FROM motivos_ausencia 
                WHERE id_motivo = @IdMotivo";

            return await connection.QueryFirstOrDefaultAsync<MotivoAusencia>(query, new { IdMotivo = idMotivo });
        }

        public async Task<IEnumerable<MotivoAusencia>> ObtenerTodos()
        {
            using var connection = GetConnection();
            var query = @"
                SELECT 
                    id_motivo AS IdMotivo,
                    nombre_motivo AS NombreMotivo, 
                    descripcion AS Descripcion,
                    fecha_creacion AS FechaCreacion,
                    fecha_modificacion AS FechaModificacion,
                    estado AS Estado
                FROM motivos_ausencia 
                ";

            return await connection.QueryAsync<MotivoAusencia>(query);
        }

        public async Task<IEnumerable<MotivoAusencia>> ObtenerActivos()
        {
            using var connection = GetConnection();
            var query = @"
                SELECT 
                    id_motivo AS IdMotivo,
                    nombre_motivo AS NombreMotivo, 
                    descripcion AS Descripcion,
                    fecha_creacion AS FechaCreacion,
                    fecha_modificacion AS FechaModificacion,
                    estado AS Estado
                FROM motivos_ausencia 
                WHERE estado = 'ACTIVO'
                ORDER BY nombre_motivo";

            return await connection.QueryAsync<MotivoAusencia>(query);
        }

        public async Task<int> Crear(MotivoAusencia motivo)
        {
            using var connection = GetConnection();
            var query = @"
                INSERT INTO motivos_ausencia (nombre_motivo, descripcion)
                VALUES (@NombreMotivo, @Descripcion);
                SELECT LAST_INSERT_ID();";

            return await connection.ExecuteScalarAsync<int>(query, motivo);
        }

        public async Task<int> Actualizar(MotivoAusencia motivo)
        {
            using var connection = GetConnection();
            var query = @"
                UPDATE motivos_ausencia 
                SET nombre_motivo = @NombreMotivo, 
                    descripcion = @Descripcion,
                    fecha_modificacion = CURRENT_TIMESTAMP
                WHERE id_motivo = @IdMotivo";

            return await connection.ExecuteAsync(query, motivo);
        }

        public async Task<int> Eliminar(int idMotivo)
        {
            using var connection = GetConnection();

            var existeRelacion = await ExisteRelacion(idMotivo);
            if (existeRelacion)
            {
                throw new InvalidOperationException("No se puede eliminar un registro con datos relacionados.");
            }

            var query = "DELETE FROM motivos_ausencia WHERE id_motivo = @IdMotivo";
            return await connection.ExecuteAsync(query, new { IdMotivo = idMotivo });
        }

        public async Task<bool> ExisteRelacion(int idMotivo)
        {
            using var connection = GetConnection();
       
            var query = @"
                        SELECT COUNT(*) 
                        FROM permisos 
                        WHERE id_motivo = @IdMotivo";

            var count = await connection.ExecuteScalarAsync<int>(query, new { IdMotivo = idMotivo });
            return count > 0;
        }





    }
}
