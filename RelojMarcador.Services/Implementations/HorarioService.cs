using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using Microsoft.Extensions.Configuration;
using RelojMarcador.Entities;
using RelojMarcador.Services.Interfaces;
using System.Data;

namespace RelojMarcador.Services.Implementations
{
    public class HorarioService : IHorarioService
    {
        private readonly string _connectionString;

        public HorarioService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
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
                SELECT id_detalle_horario, id_horario, dia_semana, hora_ingreso, hora_salida
                FROM detalle_horarios
                WHERE id_horario = @idHorario;";

            using var cmd = new MySqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@idHorario", idHorario);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                // Convertir TIME a string
                var horaIngresoTs = (TimeSpan)reader.GetValue(reader.GetOrdinal("hora_ingreso"));
                var horaSalidaTs = (TimeSpan)reader.GetValue(reader.GetOrdinal("hora_salida"));

                lista.Add(new DetalleHorario
                {
                    IdDetalleHorario = reader.GetInt32("id_detalle_horario"),
                    IdHorario = reader.GetInt32("id_horario"),
                    DiaSemana = reader.GetString("dia_semana"),
                    HoraIngreso = horaIngresoTs.ToString(@"hh\:mm"),
                    HoraSalida = horaSalidaTs.ToString(@"hh\:mm")
                });
            }

            return lista;
        }



        public async Task<bool> CrearHorarioAsync(Horario horario)
        {
            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            using var transaction = await connection.BeginTransactionAsync();
            try
            {
               
                Console.WriteLine($"=== INICIANDO CREACIÓN DE HORARIO ===");
                Console.WriteLine($"Funcionario: {horario.IdentificacionFuncionario}");
                Console.WriteLine($"Área: {horario.IdArea}");
                Console.WriteLine($"Nombre: {horario.NombreHorario}");
                Console.WriteLine($"Fecha Inicio: {horario.FechaInicio}");
                Console.WriteLine($"Estado: {horario.Estado}");
                Console.WriteLine($"Detalles count: {horario.Detalles?.Count ?? 0}");

                string insertHorario = @"
            INSERT INTO horarios (identificacion_funcionario, id_area, nombre_horario, fecha_inicio, estado)
            VALUES (@funcionario, @area, @nombre, @fecha, @estado);
            SELECT LAST_INSERT_ID();
        ";

                using var cmdHorario = new MySqlCommand(insertHorario, connection, (MySqlTransaction)transaction);
                cmdHorario.Parameters.AddWithValue("@funcionario", horario.IdentificacionFuncionario);
                cmdHorario.Parameters.AddWithValue("@area", horario.IdArea);
                cmdHorario.Parameters.AddWithValue("@nombre", horario.NombreHorario);
                cmdHorario.Parameters.AddWithValue("@fecha", horario.FechaInicio.ToString("yyyy-MM-dd"));
                cmdHorario.Parameters.AddWithValue("@estado", horario.Estado);

                var result = await cmdHorario.ExecuteScalarAsync();
                int idHorario = Convert.ToInt32(result);

                Console.WriteLine($"✓ Horario insertado con ID: {idHorario}");

                int detalleNum = 0;
                foreach (var detalle in horario.Detalles)
                {
                    detalleNum++;
                    detalle.IdHorario = idHorario;

                    
                    string horaIngreso = detalle.HoraIngreso;
                    string horaSalida = detalle.HoraSalida;

                   
                    if (!string.IsNullOrEmpty(horaIngreso) && horaIngreso.Length == 5)
                        horaIngreso += ":00";
                    if (!string.IsNullOrEmpty(horaSalida) && horaSalida.Length == 5)
                        horaSalida += ":00";

                    Console.WriteLine($"  Insertando detalle {detalleNum}:");
                    Console.WriteLine($"    - Día: {detalle.DiaSemana}");
                    Console.WriteLine($"    - Ingreso: {horaIngreso}");
                    Console.WriteLine($"    - Salida: {horaSalida}");
                    Console.WriteLine($"    - Minutos Gracia: {detalle.MinutosGracia}");

                    string insertDetalle = @"
                INSERT INTO detalle_horarios 
                (id_horario, dia_semana, hora_ingreso, hora_salida, minutos_gracia)
                VALUES (@idHorario, @dia, @hi, @hs, @mg);
            ";

                    using var cmdDetalle = new MySqlCommand(insertDetalle, connection, (MySqlTransaction)transaction);

                    
                    cmdDetalle.Parameters.Add("@idHorario", MySqlDbType.Int32).Value = detalle.IdHorario;
                    cmdDetalle.Parameters.Add("@dia", MySqlDbType.VarChar, 20).Value = detalle.DiaSemana;
                    cmdDetalle.Parameters.Add("@hi", MySqlDbType.Time).Value = TimeSpan.Parse(horaIngreso);
                    cmdDetalle.Parameters.Add("@hs", MySqlDbType.Time).Value = TimeSpan.Parse(horaSalida);
                    cmdDetalle.Parameters.Add("@mg", MySqlDbType.Int32).Value = detalle.MinutosGracia;

                    await cmdDetalle.ExecuteNonQueryAsync();
                    Console.WriteLine($"   Detalle {detalleNum} insertado");
                }

                await transaction.CommitAsync();
                Console.WriteLine($"=== HORARIO CREADO EXITOSAMENTE ===");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($" ERROR en CrearHorarioAsync:");
                Console.WriteLine($"   Mensaje: {ex.Message}");
                Console.WriteLine($"   Stack Trace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"   Inner Exception: {ex.InnerException.Message}");
                }

                await transaction.RollbackAsync();
                throw;
            }
        
    }

        public async Task<bool> EliminarHorarioAsync(int idHorario)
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
                int rows = await cmd2.ExecuteNonQueryAsync();

                await transaction.CommitAsync();
                return rows > 0;
            }
            catch
            {
                await transaction.RollbackAsync();
                return false;
            }
        }

        public async Task EliminarDetalleHorarioAsync(int idDetalleHorario)
        {
            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            string deleteDetalle = "DELETE FROM detalle_horarios WHERE id_detalle_horario = @id;";
            using var cmd = new MySqlCommand(deleteDetalle, connection);
            cmd.Parameters.AddWithValue("@id", idDetalleHorario);

            await cmd.ExecuteNonQueryAsync();
        }
    }
}
