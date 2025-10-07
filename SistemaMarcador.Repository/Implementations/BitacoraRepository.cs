using Dapper;
using MySql.Data.MySqlClient;
using RelojMarcador.Entities;
using RelojMarcador.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RelojMarcador.Repository.Implementations
{
    public class BitacoraRepository : IBitacoraRepository
    {
        private readonly string _connectionString;

        public BitacoraRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private MySqlConnection GetConnection() => new MySqlConnection(_connectionString);

        public async Task<int> RegistrarAccionAsync(Bitacora bitacora)
        {
            using var connection = GetConnection();
            var query = @"
                        INSERT INTO bitacoras 
                        (identificacion_usuario, accion, descripcion_accion)
                        VALUES (@IdentificacionUsuario, @Accion, @DescripcionAccion);
                        SELECT LAST_INSERT_ID();";

            return await connection.ExecuteScalarAsync<int>(query, bitacora);
            
        }
    }
}
