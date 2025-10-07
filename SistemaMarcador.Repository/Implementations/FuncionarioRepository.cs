using System.Data;
using Dapper;
using MySql.Data.MySqlClient;
using SistemaRelojMarcador.Entities;
using SistemaRelojMarcador.Repository.Interfaces;

namespace SistemaRelojMarcador.Repository.Implementations
{
    public class FuncionarioRepository : IFuncionarioRepository
    {
        private readonly string _connectionString;

        public FuncionarioRepository(string connectionString)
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

        public async Task<Funcionario?> ObtenerPorIdentificacion(string identificacion)
        {
            using var connection = GetConnection();
            var query = @"
                SELECT 
                    f.identificacion,
                    f.id_tipo_identificacion AS IdTipoIdentificacion,
                    f.nombre,
                    f.apellido,
                    f.correo,
                    f.contrasena_hash AS ContrasenaHash,
                    f.id_rol AS IdRol,
                    f.estado,
                    f.intentos_login AS IntentosLogin,
                    f.bloqueado,
                    f.fecha_ultimo_login AS FechaUltimoLogin,
                    f.avatar,
                    t.nombre_tipo AS NombreTipoIdentificacion,
                    r.nombre_rol AS NombreRol
                FROM funcionarios f
                INNER JOIN tipos_identificacion t ON f.id_tipo_identificacion = t.id_tipo_identificacion
                INNER JOIN roles r ON f.id_rol = r.id_rol
                WHERE f.identificacion = @Identificacion";

            return await connection.QueryFirstOrDefaultAsync<Funcionario>(
                query, new { Identificacion = identificacion }
            );
        }

        public async Task<IEnumerable<Funcionario>> ObtenerTodos()
        {
            using var connection = GetConnection();
            var query = @"
                SELECT 
                    f.*,
                    t.nombre_tipo AS NombreTipoIdentificacion,
                    r.nombre_rol AS NombreRol
                FROM funcionarios f
                INNER JOIN tipos_identificacion t ON f.id_tipo_identificacion = t.id_tipo_identificacion
                INNER JOIN roles r ON f.id_rol = r.id_rol
                ORDER BY f.nombre, f.apellido";

            return await connection.QueryAsync<Funcionario>(query);
        }

        public async Task<int> Crear(Funcionario funcionario, string identificacionUsuarioActual, string? ipUsuario = null, string? userAgent = null)
        {
            using var connection = GetConnection();
            var query = @"
                INSERT INTO funcionarios 
                (identificacion, id_tipo_identificacion, nombre, apellido, correo, contrasena_hash, id_rol, estado, avatar)
                VALUES 
                (@Identificacion, @IdTipoIdentificacion, @Nombre, @Apellido, @Correo, @ContrasenaHash, @IdRol, @Estado, @Avatar)";

            var resultado = await connection.ExecuteAsync(query, funcionario);

            // Registrar en bitácora
            if (resultado > 0)
            {
                await RegistrarBitacora(
                    identificacionUsuarioActual,
                    "CREAR",
                    "funcionarios",
                    $"Se creó el funcionario con identificación: {funcionario.Identificacion}, nombre: {funcionario.Nombre} {funcionario.Apellido}",
                    ipUsuario,
                    userAgent
                );
            }

            return resultado;
        }

        public async Task<int> Actualizar(Funcionario funcionario, string identificacionUsuarioActual, string? ipUsuario = null, string? userAgent = null)
        {
            using var connection = GetConnection();
            var query = @"
                UPDATE funcionarios 
                SET 
                    id_tipo_identificacion = @IdTipoIdentificacion,
                    nombre = @Nombre,
                    apellido = @Apellido,
                    correo = @Correo,
                    id_rol = @IdRol,
                    estado = @Estado,
                    avatar = @Avatar
                WHERE identificacion = @Identificacion";

            var resultado = await connection.ExecuteAsync(query, funcionario);

            // Registrar en bitácora
            if (resultado > 0)
            {
                await RegistrarBitacora(
                    identificacionUsuarioActual,
                    "ACTUALIZAR",
                    "funcionarios",
                    $"Se actualizó el funcionario con identificación: {funcionario.Identificacion}, nombre: {funcionario.Nombre} {funcionario.Apellido}",
                    ipUsuario,
                    userAgent
                );
            }

            return resultado;
        }

        public async Task<int> Eliminar(string identificacion, string identificacionUsuarioActual, string? ipUsuario = null, string? userAgent = null)
        {
            using var connection = GetConnection();

            // Obtener datos del funcionario antes de eliminar
            var funcionario = await ObtenerPorIdentificacion(identificacion);

            var query = "DELETE FROM funcionarios WHERE identificacion = @Identificacion";
            var resultado = await connection.ExecuteAsync(query, new { Identificacion = identificacion });

            // Registrar en bitácora
            if (resultado > 0 && funcionario != null)
            {
                await RegistrarBitacora(
                    identificacionUsuarioActual,
                    "ELIMINAR",
                    "funcionarios",
                    $"Se eliminó el funcionario con identificación: {identificacion}, nombre: {funcionario.Nombre} {funcionario.Apellido}",
                    ipUsuario,
                    userAgent
                );
            }

            return resultado;
        }

        public async Task<int> IncrementarIntentosLogin(string identificacion)
        {
            using var connection = GetConnection();
            var query = @"
                UPDATE funcionarios 
                SET intentos_login = intentos_login + 1 
                WHERE identificacion = @Identificacion;
                SELECT intentos_login FROM funcionarios WHERE identificacion = @Identificacion;";

            return await connection.ExecuteScalarAsync<int>(query, new { Identificacion = identificacion });
        }

        public async Task<int> RestablecerIntentosLogin(string identificacion)
        {
            using var connection = GetConnection();
            var query = @"
                UPDATE funcionarios 
                SET intentos_login = 0 
                WHERE identificacion = @Identificacion";

            return await connection.ExecuteAsync(query, new { Identificacion = identificacion });
        }

        public async Task<int> BloquearUsuario(string identificacion, string identificacionUsuarioActual, string? ipUsuario = null, string? userAgent = null)
        {
            using var connection = GetConnection();
            var query = @"
                UPDATE funcionarios 
                SET bloqueado = TRUE 
                WHERE identificacion = @Identificacion";

            var resultado = await connection.ExecuteAsync(query, new { Identificacion = identificacion });

            // Registrar en bitácora
            if (resultado > 0)
            {
                await RegistrarBitacora(
                    identificacionUsuarioActual,
                    "BLOQUEAR",
                    "funcionarios",
                    $"Se bloqueó el funcionario con identificación: {identificacion}",
                    ipUsuario,
                    userAgent
                );
            }

            return resultado;
        }

        public async Task<int> ActualizarUltimoLogin(string identificacion)
        {
            using var connection = GetConnection();
            var query = @"
                UPDATE funcionarios 
                SET fecha_ultimo_login = NOW() 
                WHERE identificacion = @Identificacion";

            return await connection.ExecuteAsync(query, new { Identificacion = identificacion });
        }

        public async Task<bool> ExisteRelacion(string identificacion)
        {
            using var connection = GetConnection();
            var query = @"
                SELECT COUNT(*) FROM (
                    SELECT 1 FROM marcas WHERE identificacion_funcionario = @Identificacion
                    UNION ALL
                    SELECT 1 FROM permisos WHERE identificacion_funcionario = @Identificacion
                    UNION ALL
                    SELECT 1 FROM horarios WHERE identificacion_funcionario = @Identificacion
                    UNION ALL
                    SELECT 1 FROM funcionario_areas WHERE identificacion_funcionario = @Identificacion
                    UNION ALL
                    SELECT 1 FROM inconsistencias WHERE identificacion_funcionario = @Identificacion
                ) AS relaciones";

            var count = await connection.ExecuteScalarAsync<int>(query, new { Identificacion = identificacion });
            return count > 0;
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

        public async Task<int> CambiarContrasena(string identificacion, string nuevaContrasenaHash, string identificacionAdmin, string? ipUsuario = null, string? userAgent = null)
        {
            using var connection = GetConnection();
            var query = @"
            UPDATE funcionarios 
            SET contrasena_hash = @ContrasenaHash,
                fecha_modificacion = NOW()
            WHERE identificacion = @Identificacion";

            var resultado = await connection.ExecuteAsync(query, new
            {
                Identificacion = identificacion,
                ContrasenaHash = nuevaContrasenaHash
            });

            if (resultado > 0)
            {
                await RegistrarBitacora(
                    identificacionAdmin,
                    "CAMBIO_CLAVE",
                    "funcionarios",
                    $"Se cambió la contraseña del funcionario con ID: {identificacion}",
                    ipUsuario,
                    userAgent
                );
            }

            return resultado;
        }

        public async Task<IEnumerable<Area>> ObtenerAreasPorFuncionario(string identificacion, string contrasena)
        {
            Console.WriteLine($"Buscando áreas para: {identificacion}");

            using var connection = GetConnection();

            // Calcula el hash SHA256 de la contraseña ingresada
            using var sha = System.Security.Cryptography.SHA256.Create();
            var bytes = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(contrasena));
            var hash = string.Concat(bytes.Select(b => b.ToString("x2")));

            Console.WriteLine($"Hash calculado: {hash}");

            var query = @"
                SELECT 
                    a.id_area AS IdArea, 
                    a.nombre_area AS NombreArea
                FROM funcionarios f
                INNER JOIN funcionario_areas fa ON fa.identificacion_funcionario = f.identificacion
                INNER JOIN areas a ON a.id_area = fa.id_area
                WHERE f.identificacion = @Identificacion
                  AND f.contrasena_hash = @Hash
                  AND f.estado = 'ACTIVO'
                  AND fa.estado = 'ACTIVO'
                  AND a.estado = 'ACTIVO';";

            return await connection.QueryAsync<Area>(query, new
            {
                Identificacion = identificacion,
                Hash = hash
            });
        }

        public async Task<int> RegistrarMarca(string identificacionFuncionario, int idArea, string tipoMarca, DateTime fecha, TimeSpan hora, string? detalle, string? ipOrigen)
        {
            using var connection = GetConnection();
            var query = @"
        INSERT INTO marcas 
        (identificacion_funcionario, id_area, tipo_marca, fecha_marca, hora_marca, detalle, ip_origen)
        VALUES 
        (@Identificacion, @IdArea, @TipoMarca, @Fecha, @Hora, @Detalle, @IpOrigen)";

            var resultado = await connection.ExecuteAsync(query, new
            {
                Identificacion = identificacionFuncionario,
                IdArea = idArea,
                TipoMarca = tipoMarca,
                Fecha = fecha,
                Hora = hora,
                Detalle = detalle,
                IpOrigen = ipOrigen
            });

            if (resultado > 0)
            {
                // Registrar bitacora por esta inserción
                await RegistrarBitacora(identificacionFuncionario, "INSERT", "marcas",
                    $"{{\"IdArea\":{idArea},\"TipoMarca\":\"{tipoMarca}\"}}", ipOrigen, null);
            }

            return resultado;
        }

    }
}