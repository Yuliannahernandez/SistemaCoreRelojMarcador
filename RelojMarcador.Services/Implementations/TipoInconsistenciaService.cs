using RelojMarcador.Entities;
using RelojMarcador.Repository.Interfaces;
using RelojMarcador.Services.Interfaces;
using SistemaRelojMarcador.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RelojMarcador.Services.Implementations
{
    public class TipoInconsistenciaService : ITipoInconsistenciaService
    {
        private readonly ITipoInconsistenciaRepository _repository;
        private readonly IBitacoraRepository _bitacoraRepository;

        public TipoInconsistenciaService(
            ITipoInconsistenciaRepository repository,
            IBitacoraRepository bitacoraRepository)
        {
            _repository = repository;
            _bitacoraRepository = bitacoraRepository;
        }

        public async Task<TipoInconsistencia?> ObtenerPorId(int idTipo)
        {
            return await _repository.ObtenerPorId(idTipo);
        }

        public async Task<IEnumerable<TipoInconsistencia>> ObtenerTodos()
        {
            return await _repository.ObtenerTodos();
        }

        public async Task<IEnumerable<TipoInconsistencia>> ObtenerActivos()
        {
            return await _repository.ObtenerActivos();
        }

        public async Task<int> Crear(TipoInconsistencia tipo, string identificacionUsuario)
        {
            var idCreado = await _repository.Crear(tipo);
            await RegistrarBitacoraCreacion(tipo, idCreado, identificacionUsuario);
            return idCreado;
        }

        public async Task<int> Actualizar(TipoInconsistencia tipo, string identificacionUsuario)
        {
            var datosAnteriores = await _repository.ObtenerPorId(tipo.IdTipoInconsistencia);
            var resultado = await _repository.Actualizar(tipo);

            if (resultado > 0 && datosAnteriores != null)
            {
                await RegistrarBitacoraActualizacion(datosAnteriores, tipo, identificacionUsuario);
            }

            return resultado;
        }

        public async Task<int> Eliminar(int idTipo, string identificacionUsuario)
        {
            try
            {
                var datosEliminados = await _repository.ObtenerPorId(idTipo);
                var resultado = await _repository.Eliminar(idTipo);

                if (resultado > 0 && datosEliminados != null)
                {
                    await RegistrarBitacoraEliminacion(datosEliminados, identificacionUsuario);
                }

                return resultado;
            }
            catch (InvalidOperationException ex)
            {
                throw new InvalidOperationException(ex.Message);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar el tipo de inconsistencia: {ex.Message}");
            }
        }

        public async Task<bool> ExisteRelacion(int idTipo)
        {
            return await _repository.ExisteRelacion(idTipo);
        }

        // Métodos de bitácora
        private async Task RegistrarBitacoraCreacion(TipoInconsistencia tipo, int idGenerado, string identificacionUsuario)
        {
            try
            {
                var bitacora = new Bitacora
                {
                    IdentificacionUsuario = identificacionUsuario,
                    Accion = "INSERT",
                    DescripcionAccion = System.Text.Json.JsonSerializer.Serialize(new
                    {
                        datos_insertados = new
                        {
                            nombre_tipo = tipo.NombreTipo,
                            descripcion = tipo.Descripcion
                        },
                        id_generado = idGenerado
                    })
                };

                var idBitacora = await _bitacoraRepository.RegistrarAccionAsync(bitacora);
                Console.WriteLine($" BITÁCORA TIPO INCONSISTENCIA - CREACIÓN ID: {idBitacora}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($" ERROR en bitácora: {ex.Message}");
            }
        }

        private async Task RegistrarBitacoraActualizacion(TipoInconsistencia anterior, TipoInconsistencia nuevo, string identificacionUsuario)
        {
            try
            {
                var bitacora = new Bitacora
                {
                    IdentificacionUsuario = identificacionUsuario,
                    Accion = "UPDATE",
                    DescripcionAccion = System.Text.Json.JsonSerializer.Serialize(new
                    {
                        id_registro = anterior.IdTipoInconsistencia,
                        datos_anteriores = new
                        {
                            nombre_tipo = anterior.NombreTipo,
                            descripcion = anterior.Descripcion
                        },
                        datos_nuevos = new
                        {
                            nombre_tipo = nuevo.NombreTipo,
                            descripcion = nuevo.Descripcion
                        }
                    })
                };

                var idBitacora = await _bitacoraRepository.RegistrarAccionAsync(bitacora);
                Console.WriteLine($" BITÁCORA TIPO INCONSISTENCIA - ACTUALIZACIÓN ID: {idBitacora}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($" ERROR en bitácora UPDATE: {ex.Message}");
            }
        }

        private async Task RegistrarBitacoraEliminacion(TipoInconsistencia eliminado, string identificacionUsuario)
        {
            try
            {
                var bitacora = new Bitacora
                {
                    IdentificacionUsuario = identificacionUsuario,
                    Accion = "DELETE",
                    DescripcionAccion = System.Text.Json.JsonSerializer.Serialize(new
                    {
                        id_registro = eliminado.IdTipoInconsistencia,
                        datos_eliminados = new
                        {
                            nombre_tipo = eliminado.NombreTipo,
                            descripcion = eliminado.Descripcion
                        }
                    })
                };

                var idBitacora = await _bitacoraRepository.RegistrarAccionAsync(bitacora);
                Console.WriteLine($" BITÁCORA TIPO INCONSISTENCIA - ELIMINACIÓN ID: {idBitacora}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($" ERROR en bitácora DELETE: {ex.Message}");
            }
        }
    }
}
