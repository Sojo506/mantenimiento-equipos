using Abstracciones.Entidades.Catalogos.Usuarios;
namespace Abstracciones.DTOs.Reportes;

/// <summary>
/// DTO para el reporte de productividad y carga operativa por técnico (RN-07).
/// </summary>
public class ReporteProductividadTecnicoDto
{
    public string Identificacion { get; set; } = string.Empty;
    public string NombreTecnico { get; set; } = string.Empty;
    public string Especialidad { get; set; } = string.Empty;
    public bool Disponible { get; set; }
    public int OrdenesEnProceso { get; set; }
    public int OrdenesAsignadas { get; set; }
    public int OrdenesCerradas { get; set; }
    public decimal HorasTotalesRegistradas { get; set; }
}
