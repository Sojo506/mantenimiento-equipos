using Abstracciones.DTOs.Procesos;
using Abstracciones.DTOs.Planes;

namespace Abstracciones.Interfaces.Flujo.Procesos;

public interface IServicioProcesoAutomatico
{
    Task<ResultadoProcesoAutomaticoDto> EjecutarAsync(CancellationToken cancellationToken = default);
}
