
using Abstracciones.Entidades.Catalogos.Comun;
using Abstracciones.Entidades.Catalogos.Equipos;
using Abstracciones.Entidades.Catalogos.Fallas;
using Abstracciones.Entidades.Catalogos.Ordenes;
using Abstracciones.Entidades.Catalogos.Usuarios;
namespace Abstracciones.Interfaces.Flujo.Catalogos;

/// <summary>
/// Contrato para la consulta de catálogos generales en la capa de negocio.
/// </summary>
public interface IServicioCatalogos
{
    Task<IEnumerable<Estado>> ObtenerEstadosAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<TipoUsuario>> ObtenerTiposUsuarioAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<TipoEquipo>> ObtenerTiposEquipoAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Marca>> ObtenerMarcasAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Modelo>> ObtenerModelosAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Ubicacion>> ObtenerUbicacionesAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Especialidad>> ObtenerEspecialidadesAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<TipoOrden>> ObtenerTiposOrdenAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<TipoGravedad>> ObtenerTiposGravedadAsync(CancellationToken cancellationToken = default);
}
