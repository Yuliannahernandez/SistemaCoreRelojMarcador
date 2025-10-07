using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RelojMarcador.Entities;
using RelojMarcador.Repository.Interfaces;
using MySql.Data.MySqlClient;
using System.Data;
using System.Text.Json;

namespace RelojMarcador.Repository.Implementations
{
    public class HorarioRepository : IHorarioRepository
    {
        private readonly string _connectionString;

        public HorarioRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        //Método para registrar acciones en bitácora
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

        public async Task<List<Horario>> ObtenerHorariosPorFuncionarioAsync(string identificacion)
        {
            var lista = new List<Horario>();

            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            string query = @"
                SELECT h.id_horario, h.identificacion_funcionario, h.id_area, a.nombre_area AS nombre_area,
                       h.nombre_horario, h.fecha_inicio, h.estado
                FROM horarios h
                JOIN areas a ON a.id_area = h.id_area
                WHERE h.identificacion_funcionario = @identificacion;
            ";

            using var cmd = new MySqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@identificacion", identificacion);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                lista.Add(new Horario
                {
                    IdHorario = reader.GetInt32("id_horario"),
                    IdentificacionFuncionario = reader.GetString("identificacion_funcionario"),
                    IdArea = reader.GetInt32("id_area"),
                    NombreArea = reader.GetString("nombre_area"),
                    NombreHorario = reader.GetString("nombre_horario"),
                    FechaInicio = reader.GetDateTime("fecha_inicio"),
                    Estado = reader.GetString("estado"),
                    Detalles = new List<DetalleHorario>()
                });
            }

            return lista;
        }

        public async Task<List<DetalleHorario>> ObtenerDetalleHorariosAsync(int idHorario)
        {
            var lista = new List<DetalleHorario>();

            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            string query = @"
                SELECT id_detalle_horario, id_horario, dia_semana, hora_ingreso, hora_salida, minutos_gracia
                FROM detalle_horarios
                WHERE id_horario = @idHorario;
            ";

            using var cmd = new MySqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@idHorario", idHorario);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                lista.Add(new DetalleHorario
                {
                    IdDetalleHorario = reader.GetInt32("id_detalle_horario"),
                    IdHorario = reader.GetInt32("id_horario"),
                    DiaSemana = reader.GetString("dia_semana"),
                    HoraIngreso = reader.GetString("hora_ingreso"),
                    HoraSalida = reader.GetString("hora_salida"),
                    MinutosGracia = reader.GetInt32("minutos_gracia")
                });
            }

            return lista;
        }

        public async Task<int> CrearHorarioAsync(Horario horario)
        {
            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            using var transaction = await connection.BeginTransactionAsync();
            try
            {
                string insertHorario = @"
                    INSERT INTO horarios (identificacion_funcionario, id_area, nombre_horario, fecha_inicio, estado)
                    VALUES (@funcionario, @area, @nombre, @fecha, @estado);
                    SELECT LAST_INSERT_ID();
                ";

                using var cmdHorario = new MySqlCommand(insertHorario, connection, (MySqlTransaction)transaction);
                cmdHorario.Parameters.AddWithValue("@funcionario", horario.IdentificacionFuncionario);
                cmdHorario.Parameters.AddWithValue("@area", horario.IdArea);
                cmdHorario.Parameters.AddWithValue("@nombre", horario.NombreHorario);
                cmdHorario.Parameters.AddWithValue("@fecha", horario.FechaInicio);
                cmdHorario.Parameters.AddWithValue("@estado", horario.Estado);

                int idHorario = Convert.ToInt32(await cmdHorario.ExecuteScalarAsync());

                // Insertar detalles
                foreach (var detalle in horario.Detalles)
                {
                    detalle.IdHorario = idHorario;
                    await InsertarDetalleHorarioAsync(detalle, connection, transaction);
                }

                await transaction.CommitAsync();

                //Registrar bitácora
                await RegistrarBitacora(
                    horario.IdentificacionFuncionario,
                    "INSERT",
                    "horarios",
                    JsonSerializer.Serialize(horario)
                );

                return idHorario;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // Método público para insertar detalles fuera de transacción
        public async Task InsertarDetalleHorarioAsync(DetalleHorario detalle)
        {
            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();
            await using var transaction = await connection.BeginTransactionAsync();

            try
            {
                await InsertarDetalleHorarioAsync(detalle, connection, transaction);
                await transaction.CommitAsync();

                //  Registrar bitácora
                await RegistrarBitacora(
                    "SISTEMA",
                    "INSERT",
                    "detalle_horarios",
                    JsonSerializer.Serialize(detalle)
                );
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // Método privado para inserción dentro de transacción
        private async Task InsertarDetalleHorarioAsync(DetalleHorario detalle, MySqlConnection connection, MySqlTransaction transaction)
        {
            string insertDetalle = @"
                INSERT INTO detalle_horarios (id_horario, dia_semana, hora_ingreso, hora_salida, minutos_gracia)
                VALUES (@idHorario, @dia, @hi, @hs, @mg);
            ";

            using var cmdDetalle = new MySqlCommand(insertDetalle, connection, transaction);
            cmdDetalle.Parameters.AddWithValue("@idHorario", detalle.IdHorario);
            cmdDetalle.Parameters.AddWithValue("@dia", detalle.DiaSemana);
            cmdDetalle.Parameters.AddWithValue("@hi", detalle.HoraIngreso);
            cmdDetalle.Parameters.AddWithValue("@hs", detalle.HoraSalida);
            cmdDetalle.Parameters.AddWithValue("@mg", detalle.MinutosGracia);

            await cmdDetalle.ExecuteNonQueryAsync();
        }

        public async Task EliminarDetalleHorarioAsync(int idDetalleHorario)
        {
            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            string deleteDetalle = "DELETE FROM detalle_horarios WHERE id_detalle_horario = @id;";
            using var cmd = new MySqlCommand(deleteDetalle, connection);
            cmd.Parameters.AddWithValue("@id", idDetalleHorario);

            await cmd.ExecuteNonQueryAsync();

            // Registrar bitácora
            await RegistrarBitacora(
                "SISTEMA",
                "DELETE",
                "detalle_horarios",
                $"{{\"id_detalle_horario\": {idDetalleHorario}}}"
            );
        }

        public async Task EliminarHorarioAsync(int idHorario)
        {
            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            using var transaction = await connection.BeginTransactionAsync();
            try
            {
                string deleteDetalles = "DELETE FROM detalle_horarios WHERE id_horario = @id;";
                using var cmd1 = new MySqlCommand(deleteDetalles, connection, (MySqlTransaction)transaction);
                cmd1.Parameters.AddWithValue("@id", idHorario);
                await cmd1.ExecuteNonQueryAsync();

                string deleteHorario = "DELETE FROM horarios WHERE id_horario = @id;";
                using var cmd2 = new MySqlCommand(deleteHorario, connection, (MySqlTransaction)transaction);
                cmd2.Parameters.AddWithValue("@id", idHorario);
                await cmd2.ExecuteNonQueryAsync();

                await transaction.CommitAsync();

                // Registrar bitácora
                await RegistrarBitacora(
                    "SISTEMA",
                    "DELETE",
                    "horarios",
                    $"{{\"id_horario\": {idHorario}}}"
                );
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
