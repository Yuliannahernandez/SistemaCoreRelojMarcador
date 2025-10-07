using MySql.Data.MySqlClient;
using RelojMarcador.Repository.Interfaces;
using SistemaRelojMarcador.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;

namespace RelojMarcador.Repository.Implementations
{
    public class AreaRepository : IAreaRepository
    {
        private readonly string _connectionString;

        public AreaRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private MySqlConnection GetConnection() => new MySqlConnection(_connectionString);

        // --- Método de Bitácora ---
        private async Task RegistrarBitacoraAsync(string identificacionUsuario, string accion, string tablaAfectada, string descripcion)
        {
            using var connection = GetConnection();
            string query = @"
                INSERT INTO bitacoras 
                (identificacion_usuario, accion, tabla_afectada, descripcion_accion) 
                VALUES (@IdentificacionUsuario, @Accion, @TablaAfectada, @DescripcionAccion)";

            await connection.ExecuteAsync(query, new
            {
                IdentificacionUsuario = identificacionUsuario,
                Accion = accion,
                TablaAfectada = tablaAfectada,
                DescripcionAccion = descripcion
            });
        }

        // --- Obtener todas las áreas ---
        public List<Area> GetAreas()
        {
            var lista = new List<Area>();

            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new MySqlCommand(@"
                    SELECT id_area, nombre_area, descripcion, jefe_area, 
                           fecha_creacion, fecha_modificacion, estado
                    FROM areas", conn);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Area
                        {
                            IdArea = reader.GetInt32("id_area"),
                            NombreArea = reader.GetString("nombre_area"),
                            Descripcion = reader.IsDBNull("descripcion") ? "" : reader.GetString("descripcion"),
                            JefeArea = reader.IsDBNull("jefe_area") ? "" : reader.GetString("jefe_area"),
                            FechaCreacion = reader.GetDateTime("fecha_creacion"),
                            FechaModificacion = reader.GetDateTime("fecha_modificacion"),
                            Estado = reader.GetString("estado")
                        });
                    }
                }
            }

            return lista;
        }

        // --- Obtener área por ID ---
        public Area? GetAreaById(int idArea)
        {
            Area? area = null;

            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new MySqlCommand(@"
                    SELECT id_area, nombre_area, descripcion, jefe_area, 
                           fecha_creacion, fecha_modificacion, estado
                    FROM areas
                    WHERE id_area = @id", conn);

                cmd.Parameters.AddWithValue("@id", idArea);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        area = new Area
                        {
                            IdArea = reader.GetInt32("id_area"),
                            NombreArea = reader.GetString("nombre_area"),
                            Descripcion = reader.IsDBNull("descripcion") ? "" : reader.GetString("descripcion"),
                            JefeArea = reader.IsDBNull("jefe_area") ? "" : reader.GetString("jefe_area"),
                            FechaCreacion = reader.GetDateTime("fecha_creacion"),
                            FechaModificacion = reader.GetDateTime("fecha_modificacion"),
                            Estado = reader.GetString("estado")
                        };
                    }
                }
            }

            return area;
        }

        // --- Insertar área ---
        public async void InsertArea(Area area)
        {
            using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();

            var cmd = new MySqlCommand(@"
                INSERT INTO areas (nombre_area, descripcion, jefe_area, estado, fecha_creacion, fecha_modificacion) 
                VALUES (@nombre, @desc, @jefe, @estado, NOW(), NOW())", conn);

            cmd.Parameters.AddWithValue("@nombre", area.NombreArea);
            cmd.Parameters.AddWithValue("@desc", area.Descripcion);
            cmd.Parameters.AddWithValue("@jefe", string.IsNullOrEmpty(area.JefeArea) ? null : area.JefeArea);
            cmd.Parameters.AddWithValue("@estado", area.Estado);

            await cmd.ExecuteNonQueryAsync();

            // Registrar en bitácora
            await RegistrarBitacoraAsync(
                area.JefeArea ?? "ADMIN",
                "INSERT",
                "areas",
                $"{{\"nombre_area\": \"{area.NombreArea}\", \"estado\": \"{area.Estado}\"}}"
            );
        }

        // --- Actualizar área ---
        public async void UpdateArea(Area area)
        {
            using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();

            var cmd = new MySqlCommand(@"
                UPDATE areas 
                SET nombre_area = @nombre, 
                    descripcion = @desc, 
                    jefe_area = @jefe, 
                    estado = @estado, 
                    fecha_modificacion = NOW()
                WHERE id_area = @id", conn);

            cmd.Parameters.AddWithValue("@id", area.IdArea);
            cmd.Parameters.AddWithValue("@nombre", area.NombreArea);
            cmd.Parameters.AddWithValue("@desc", area.Descripcion);
            cmd.Parameters.AddWithValue("@jefe", string.IsNullOrEmpty(area.JefeArea) ? DBNull.Value : area.JefeArea);
            cmd.Parameters.AddWithValue("@estado", area.Estado);

            await cmd.ExecuteNonQueryAsync();

            // Registrar en bitácora
            await RegistrarBitacoraAsync(
                area.JefeArea ?? "ADMIN",
                "UPDATE",
                "areas",
                $"{{\"id_area\": {area.IdArea}, \"nombre_area\": \"{area.NombreArea}\"}}"
            );
        }

        // --- Eliminar área ---
        public async void DeleteArea(int idArea)
        {
            using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();

            var cmd = new MySqlCommand("DELETE FROM areas WHERE id_area = @id", conn);
            cmd.Parameters.AddWithValue("@id", idArea);
            await cmd.ExecuteNonQueryAsync();

            // Registrar en bitácora
            await RegistrarBitacoraAsync(
                "ADMIN",
                "DELETE",
                "areas",
                $"{{\"id_area\": {idArea}}}"
            );
        }
    }
}