using Abstracciones.Entidades.Catalogos.Comun;
using Abstracciones.Entidades.Catalogos.Ordenes;
namespace Abstracciones.DTOs.Reportes;

/// <summary>
/// DTO para el reporte consolidado de órdenes de trabajo por estado, prioridad, tiempos y costos.
/// </summary>
public class ReporteOrdenesEstadoDto
{
    public int NumeroOrden { get; set; }
    public string CodigoEquipo { get; set; } = string.Empty;
    public string EquipoNombre { get; set; } = string.Empty;
    public string TipoOrden { get; set; } = string.Empty;
    public string Prioridad { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string TecnicoAsignado { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; }
    public DateTime FechaLimite { get; set; }
    public decimal TiempoInvertidoHoras { get; set; }
    public decimal CostoRepuestos { get; set; }
}
