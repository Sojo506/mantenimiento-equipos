using Abstracciones.Entidades.Catalogos.Equipos;
namespace Abstracciones.DTOs.Reportes;

/// <summary>
/// DTO para el reporte de equipos críticos y reincidencia de fallas (RN-03).
/// </summary>
public class ReporteEquipoCriticoDto
{
    public string CodigoEquipo { get; set; } = string.Empty;
    public string NombreEquipo { get; set; } = string.Empty;
    public string TipoEquipo { get; set; } = string.Empty;
    public string Ubicacion { get; set; } = string.Empty;
    public string EstadoActual { get; set; } = string.Empty;
    public int TotalFallasRegistradas { get; set; }
    public int OrdenesAbiertas { get; set; }
    public int OrdenesCerradas { get; set; }
    public decimal HorasMantenimientoTotal { get; set; }
}
