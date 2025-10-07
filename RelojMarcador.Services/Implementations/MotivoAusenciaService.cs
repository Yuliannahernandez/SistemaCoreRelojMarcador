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
    public class MotivoAusenciaService : IMotivoAusenciaService
    {
        private readonly IMotivoAusenciaRepository _repository;
        private readonly IBitacoraRepository _bitacoraRepository;

        public MotivoAusenciaService(
            IMotivoAusenciaRepository repository,
            IBitacoraRepository bitacoraRepository)
        {
            _repository = repository;
            _bitacoraRepository = bitacoraRepository;
        }

        public async Task<MotivoAusencia?> ObtenerPorId(int idMotivo)
        {
            return await _repository.ObtenerPorId(idMotivo);
        }

        public async Task<IEnumerable<MotivoAusencia>> ObtenerTodos()
        {
            return await _repository.ObtenerTodos();
        }

        public async Task<IEnumerable<MotivoAusencia>> ObtenerActivos()
        {
            return await _repository.ObtenerActivos();
        }

        public async Task<int> Crear(MotivoAusencia motivo, string identificacionUsuario)
        {
            var idCreado = await _repository.Crear(motivo);
            await RegistrarBitacoraCreacion(motivo, idCreado, identificacionUsuario);
            return idCreado;
        }

        public async Task<int> Actualizar(MotivoAusencia motivo, string identificacionUsuario)
        {
            var datosAnteriores = await _repository.ObtenerPorId(motivo.IdMotivo);
            var resultado = await _repository.Actualizar(motivo);

            if (resultado > 0 && datosAnteriores != null)
            {
                await RegistrarBitacoraActualizacion(datosAnteriores, motivo, identificacionUsuario);
            }

            return resultado;
        }

        public async Task<int> Eliminar(int idMotivo, string identificacionUsuario)
        {
            try
            {
                var datosEliminados = await _repository.ObtenerPorId(idMotivo);
                var resultado = await _repository.Eliminar(idMotivo);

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
                throw new Exception($"Error al eliminar el motivo de ausencia: {ex.Message}");
            }
        }

        public async Task<bool> ExisteRelacion(int idMotivo)
        {
            return await _repository.ExisteRelacion(idMotivo);
        }

        private async Task RegistrarBitacoraCreacion(MotivoAusencia motivo, int idGenerado, string identificacionUsuario)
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
                            nombre_motivo = motivo.NombreMotivo,
                            descripcion = motivo.Descripcion
                        },
                        id_generado = idGenerado
                    })
                };

                var idBitacora = await _bitacoraRepository.RegistrarAccionAsync(bitacora);
                Console.WriteLine($" BITÁCORA MOTIVO AUSENCIA - CREACIÓN ID: {idBitacora}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($" ERROR en bitácora: {ex.Message}");
            }
        }

        private async Task RegistrarBitacoraActualizacion(MotivoAusencia anterior, MotivoAusencia nuevo, string identificacionUsuario)
        {
            try
            {
                var bitacora = new Bitacora
                {
                    IdentificacionUsuario = identificacionUsuario,
                    Accion = "UPDATE",
                    DescripcionAccion = System.Text.Json.JsonSerializer.Serialize(new
                    {
                        id_registro = anterior.IdMotivo,
                        datos_anteriores = new
                        {
                            nombre_motivo = anterior.NombreMotivo,
                            descripcion = anterior.Descripcion
                        },
                        datos_nuevos = new
                        {
                            nombre_motivo = nuevo.NombreMotivo,
                            descripcion = nuevo.Descripcion
                        }
                    })
                };

                var idBitacora = await _bitacoraRepository.RegistrarAccionAsync(bitacora);
                Console.WriteLine($" BITÁCORA MOTIVO AUSENCIA - ACTUALIZACIÓN ID: {idBitacora}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($" ERROR en bitácora UPDATE: {ex.Message}");
            }
        }

        private async Task RegistrarBitacoraEliminacion(MotivoAusencia eliminado, string identificacionUsuario)
        {
            try
            {
                var bitacora = new Bitacora
                {
                    IdentificacionUsuario = identificacionUsuario,
                    Accion = "DELETE",
                    DescripcionAccion = System.Text.Json.JsonSerializer.Serialize(new
                    {
                        id_registro = eliminado.IdMotivo,
                        datos_eliminados = new
                        {
                            nombre_motivo = eliminado.NombreMotivo,
                            descripcion = eliminado.Descripcion
                        }
                    })
                };

                var idBitacora = await _bitacoraRepository.RegistrarAccionAsync(bitacora);
                Console.WriteLine($" BITÁCORA MOTIVO AUSENCIA - ELIMINACIÓN ID: {idBitacora}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($" ERROR en bitácora DELETE: {ex.Message}");
            }
        }
    }
}
