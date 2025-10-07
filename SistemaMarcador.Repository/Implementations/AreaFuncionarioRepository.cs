using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using SistemaRelojMarcador.Entities;
using RelojMarcador.Repository.Interfaces;
using RelojMarcador.Entities;
using System.Data;
using System.Text.Json;

namespace RelojMarcador.Repository.Implementations
{
    public class AreaFuncionarioRepository : IAreaFuncionarioRepository
    {
        private readonly string _connectionString;

        public AreaFuncionarioRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Método para registrar en bitácora
        private async Task RegistrarBitacora(
            string identificacionUsuario,
            string accion,
            string tablaAfectada,
            string descripcion,
            string? ipUsuario = null,
            string? userAgent = null)
        {
            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            var query = @"
                INSERT INTO bitacoras 
                (identificacion_usuario, accion, tabla_afectada, descripcion_accion, ip_usuario, user_agent)
                VALUES 
                (@IdentificacionUsuario, @Accion, @TablaAfectada, @DescripcionAccion, @IpUsuario, @UserAgent)";

            using var cmd = new MySqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@IdentificacionUsuario", identificacionUsuario);
            cmd.Parameters.AddWithValue("@Accion", accion);
            cmd.Parameters.AddWithValue("@TablaAfectada", tablaAfectada);
            cmd.Parameters.AddWithValue("@DescripcionAccion", descripcion);
            cmd.Parameters.AddWithValue("@IpUsuario", ipUsuario ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@UserAgent", userAgent ?? (object)DBNull.Value);

            await cmd.ExecuteNonQueryAsync();
        }

        // Obtiene todas las asignaciones de un área específica
        public async Task<List<FuncionarioArea>> ObtenerPorAreaAsync(int idArea)
        {
            var lista = new List<FuncionarioArea>();

            using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = @"
                SELECT fa.id_funcionario_area, fa.identificacion_funcionario,
                       fa.id_area, fa.fecha_asignacion, fa.estado,
                       f.nombre, f.apellido
                FROM funcionario_areas fa
                INNER JOIN funcionarios f ON f.identificacion = fa.identificacion_funcionario
                WHERE fa.id_area = @idArea AND fa.estado = 'ACTIVO';";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@idArea", idArea);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                lista.Add(new FuncionarioArea
                {
                    IdFuncionarioArea = reader.GetInt32("id_funcionario_area"),
                    IdentificacionFuncionario = reader.GetString("identificacion_funcionario"),
                    NombreFuncionario = reader.GetString("nombre"),
                    ApellidoFuncionario = reader.GetString("apellido"),
                    IdArea = reader.GetInt32("id_area"),
                    FechaAsignacion = reader.GetDateTime("fecha_asignacion"),
                    Estado = reader.GetString("estado")
                });
            }

            return lista;
        }

        // Obtiene todas las asignaciones de un funcionario
        public async Task<List<FuncionarioArea>> GetByFuncionarioAsync(string identificacionFuncionario)
        {
            var lista = new List<FuncionarioArea>();

            using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = @"
                SELECT fa.id_funcionario_area, fa.identificacion_funcionario,
                       a.nombre_area AS nombre_area,
                       fa.id_area, fa.fecha_asignacion, fa.estado
                FROM funcionario_areas fa
                INNER JOIN areas a ON a.id_area = fa.id_area
                WHERE fa.identificacion_funcionario = @identificacion AND fa.estado = 'ACTIVO';";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@identificacion", identificacionFuncionario);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                lista.Add(new FuncionarioArea
                {
                    IdFuncionarioArea = reader.GetInt32("id_funcionario_area"),
                    IdentificacionFuncionario = reader.GetString("identificacion_funcionario"),
                    NombreArea = reader.GetString("nombre_area"),
                    IdArea = reader.GetInt32("id_area"),
                    FechaAsignacion = reader.GetDateTime("fecha_asignacion"),
                    Estado = reader.GetString("estado")
                });
            }

            return lista;
        }

        // Inserta una nueva asignación
        public async Task Insert(FuncionarioArea fa)
        {
            using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = @"
                INSERT INTO funcionario_areas (identificacion_funcionario, id_area, fecha_asignacion, estado)
                VALUES (@identificacion, @idArea, @fecha, @estado);";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@identificacion", fa.IdentificacionFuncionario);
            cmd.Parameters.AddWithValue("@idArea", fa.IdArea);
            cmd.Parameters.AddWithValue("@fecha", fa.FechaAsignacion);
            cmd.Parameters.AddWithValue("@estado", fa.Estado);

            await cmd.ExecuteNonQueryAsync();

            //Registrar en bitácora
            await RegistrarBitacora(
                identificacionUsuario: fa.IdentificacionFuncionario,
                accion: "INSERT",
                tablaAfectada: "funcionario_areas",
                descripcion: JsonSerializer.Serialize(fa)
            );
        }

        // Elimina una asignación
        public async Task Delete(int idFuncionarioArea)
        {
            string? identificacionFuncionario = await GetIdentificacionByFuncionario(idFuncionarioArea);

            using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = "DELETE FROM funcionario_areas WHERE id_funcionario_area = @id;";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", idFuncionarioArea);

            await cmd.ExecuteNonQueryAsync();

            // Registrar en bitácora
            await RegistrarBitacora(
                identificacionUsuario: identificacionFuncionario ?? "DESCONOCIDO",
                accion: "DELETE",
                tablaAfectada: "funcionario_areas",
                descripcion: $"{{\"id_funcionario_area\": {idFuncionarioArea}}}"
            );
        }

        // Verifica si la asignación tiene datos relacionados
        public async Task<bool> TieneDatosRelacionados(int idFuncionarioArea)
        {
            using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = @"SELECT COUNT(*) FROM registros_horarios WHERE id_funcionario_area = @id;";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", idFuncionarioArea);

            var count = Convert.ToInt32(await cmd.ExecuteScalarAsync());
            return count > 0;
        }

        // Obtiene la identificación de un funcionario por id
        public async Task<string> GetIdentificacionByFuncionario(int idFuncionarioArea)
        {
            using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = @"SELECT identificacion_funcionario FROM funcionario_areas WHERE id_funcionario_area = @id;";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", idFuncionarioArea);

            var result = await cmd.ExecuteScalarAsync();
            return result?.ToString() ?? string.Empty;
        }
    }
}