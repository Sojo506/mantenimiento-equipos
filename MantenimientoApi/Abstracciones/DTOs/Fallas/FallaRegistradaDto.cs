namespace Abstracciones.DTOs.Fallas;

/// <summary>
/// DTO de salida con el detalle de una falla registrada y el estado resultante del equipo.
/// </summary>
public class FallaRegistradaDto
{
    public int Id { get; set; }
    public string CodigoEquipo { get; set; } = string.Empty;
    public string EquipoNombre { get; set; } = string.Empty;
    public int EstadoEquipoActual { get; set; }
    public string EstadoEquipoNombre { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public int IdTipoGravedad { get; set; }
    public string GravedadNombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public int NumeroOrden { get; set; }
    public bool PasoAEnRiesgoAutomatico { get; set; }
}
