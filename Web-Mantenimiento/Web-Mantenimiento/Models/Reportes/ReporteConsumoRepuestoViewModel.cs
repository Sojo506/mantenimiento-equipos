namespace Web_Mantenimiento.Models.Reportes;

public class ReporteConsumoRepuestoViewModel
{
    public string CodigoRepuesto { get; set; } = string.Empty;
    public string NombreRepuesto { get; set; } = string.Empty;
    public int CantidadTotalConsumida { get; set; }
    public decimal CostoTotalAcumulado { get; set; }
    public int NumeroDeOrdenes { get; set; }
}
