
using Abstracciones.Entidades.Fallas;
namespace Abstracciones.Interfaces.DA.Fallas;

/// <summary>
/// Contrato de acceso a datos para fallas registradas.
/// </summary>
public interface IRepositorioFallaRegistrada
{
    Task<IEnumerable<FallaRegistrada>> ObtenerTodasAsync(CancellationToken cancellationToken = default);
    Task<FallaRegistrada?> ObtenerPorIdAsync(int idFalla, CancellationToken cancellationToken = default);
    Task<IEnumerable<FallaRegistrada>> ObtenerPorEquipoAsync(string codigoEquipo, CancellationToken cancellationToken = default);
    Task<int> ContarFallasUltimosMesesAsync(string codigoEquipo, int meses, CancellationToken cancellationToken = default);
    Task AgregarAsync(FallaRegistrada falla, CancellationToken cancellationToken = default);
    Task GuardarCambiosAsync(CancellationToken cancellationToken = default);
}
