using System.Data;
using Dapper;
using MySql.Data.MySqlClient;
using SistemaRelojMarcador.Entities;
using SistemaRelojMarcador.Repository.Interfaces;

namespace SistemaRelojMarcador.Repository.Implementations
{
    public class RolRepository : IRolRepository
    {
        private readonly string _connectionString;

        public RolRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private IDbConnection GetConnection()
        {
            return new MySqlConnection(_connectionString);
        }

        private async Task RegistrarBitacora(string identificacionUsuario, string accion, string tablaAfectada,
            string descripcion, string? ipUsuario = null, string? userAgent = null)
        {
            using var connection = GetConnection();
            var query = @"
                INSERT INTO bitacoras 
                (identificacion_usuario, accion, tabla_afectada, descripcion_accion, ip_usuario, user_agent)
                VALUES 
                (@IdentificacionUsuario, @Accion, @TablaAfectada, @DescripcionAccion, @IpUsuario, @UserAgent)";

            await connection.ExecuteAsync(query, new
            {
                IdentificacionUsuario = identificacionUsuario,
                Accion = accion,
                TablaAfectada = tablaAfectada,
                DescripcionAccion = descripcion,
                IpUsuario = ipUsuario,
                UserAgent = userAgent
            });
        }

        public async Task<Rol?> ObtenerPorId(int idRol)
        {
            using var connection = GetConnection();
            var query = @"
                SELECT 
                    id_rol AS IdRol,
                    nombre_rol AS NombreRol,
                    descripcion AS Descripcion,
                    fecha_creacion AS FechaCreacion,
                    fecha_modificacion AS FechaModificacion,
                    estado AS Estado
                FROM roles 
                WHERE id_rol = @IdRol";
            return await connection.QueryFirstOrDefaultAsync<Rol>(query, new { IdRol = idRol });
        }

        public async Task<IEnumerable<Rol>> ObtenerTodos()
        {
            using var connection = GetConnection();
            var query = @"
                SELECT 
                    id_rol AS IdRol,
                    nombre_rol AS NombreRol,
                    descripcion AS Descripcion,
                    fecha_creacion AS FechaCreacion,
                    fecha_modificacion AS FechaModificacion,
                    estado AS Estado
                FROM roles 
                ORDER BY nombre_rol";
            return await connection.QueryAsync<Rol>(query);
        }

        public async Task<IEnumerable<Rol>> ObtenerActivos()
        {
            using var connection = GetConnection();
            var query = @"
                SELECT 
                    id_rol AS IdRol,
                    nombre_rol AS NombreRol,
                    descripcion AS Descripcion,
                    fecha_creacion AS FechaCreacion,
                    fecha_modificacion AS FechaModificacion,
                    estado AS Estado
                FROM roles 
                WHERE estado = 'ACTIVO' 
                ORDER BY nombre_rol";
            return await connection.QueryAsync<Rol>(query);
        }

        public async Task<int> Crear(Rol rol, string identificacionUsuarioActual, string? ipUsuario = null, string? userAgent = null)
        {
            using var connection = GetConnection();
            var query = @"
                INSERT INTO roles (nombre_rol, descripcion, estado)
                VALUES (@NombreRol, @Descripcion, @Estado);
                SELECT LAST_INSERT_ID();";

            var idRolCreado = await connection.ExecuteScalarAsync<int>(query, rol);

            // Registrar en bitácora
            if (idRolCreado > 0)
            {
                await RegistrarBitacora(
                    identificacionUsuarioActual,
                    "CREAR",
                    "roles",
                    $"Se creó el rol: {rol.NombreRol} (ID: {idRolCreado})",
                    ipUsuario,
                    userAgent
                );
            }

            return idRolCreado;
        }

        public async Task<int> Actualizar(Rol rol, string identificacionUsuarioActual, string? ipUsuario = null, string? userAgent = null)
        {
            using var connection = GetConnection();
            var query = @"
                UPDATE roles 
                SET nombre_rol = @NombreRol, 
                    descripcion = @Descripcion, 
                    estado = @Estado
                WHERE id_rol = @IdRol";

            var resultado = await connection.ExecuteAsync(query, rol);

            // Registrar en bitácora
            if (resultado > 0)
            {
                await RegistrarBitacora(
                    identificacionUsuarioActual,
                    "ACTUALIZAR",
                    "roles",
                    $"Se actualizó el rol: {rol.NombreRol} (ID: {rol.IdRol})",
                    ipUsuario,
                    userAgent
                );
            }

            return resultado;
        }

        public async Task<int> Eliminar(int idRol, string identificacionUsuarioActual, string? ipUsuario = null, string? userAgent = null)
        {
            using var connection = GetConnection();

            // Obtener datos del rol antes de eliminar
            var rol = await ObtenerPorId(idRol);

            var query = "DELETE FROM roles WHERE id_rol = @IdRol";
            var resultado = await connection.ExecuteAsync(query, new { IdRol = idRol });

            // Registrar en bitácora
            if (resultado > 0 && rol != null)
            {
                await RegistrarBitacora(
                    identificacionUsuarioActual,
                    "ELIMINAR",
                    "roles",
                    $"Se eliminó el rol: {rol.NombreRol} (ID: {idRol})",
                    ipUsuario,
                    userAgent
                );
            }

            return resultado;
        }

        public async Task<bool> ExisteRelacion(int idRol)
        {
            using var connection = GetConnection();
            var query = "SELECT COUNT(*) FROM funcionarios WHERE id_rol = @IdRol";
            var count = await connection.ExecuteScalarAsync<int>(query, new { IdRol = idRol });
            return count > 0;
        }

        public Task<int> Crear(Rol rol)
        {
            throw new NotImplementedException();
        }

        public Task<int> Actualizar(Rol rol)
        {
            throw new NotImplementedException();
        }

        public Task<int> Eliminar(int idRol)
        {
            throw new NotImplementedException();
        }
    }
}