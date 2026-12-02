namespace Web_Mantenimiento.Models.Ordenes.Lectura;

public class OrdenViewModel
{
    public int Numero { get; set; }
    public string CodigoEquipo { get; set; } = string.Empty;
    public string EquipoNombre { get; set; } = string.Empty;
    public string IdentificacionSolicitante { get; set; } = string.Empty;
    public string SolicitanteNombre { get; set; } = string.Empty;
    public string? IdentificacionTecnico { get; set; }
    public string? TecnicoNombre { get; set; }
    public int IdTipoOrden { get; set; }
    public string TipoOrdenNombre { get; set; } = string.Empty;
    public string Prioridad { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; }
    public DateTime FechaLimite { get; set; }
    public decimal TiempoInvertido { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public bool SinRepuestos { get; set; }
    public string? JustificacionSinRepuestos { get; set; }
    public int IdEstado { get; set; }
    public string EstadoNombre { get; set; } = string.Empty;
    public string RowVersion { get; set; } = string.Empty;
    public List<OrdenRepuestoViewModel> Repuestos { get; set; } = new();

    public bool EstaCerrada => IdEstado == 11;
    public bool EstaVencida => !EstaCerrada && FechaLimite < DateTime.UtcNow;
    public decimal CostoRepuestos => Repuestos.Sum(r => r.Subtotal);
}
