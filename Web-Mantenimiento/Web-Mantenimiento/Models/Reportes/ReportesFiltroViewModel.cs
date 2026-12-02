namespace Web_Mantenimiento.Models.Reportes;

public class ReportesFiltroViewModel
{
    public DateTime FechaInicio { get; set; } = new DateTime(2026, 1, 1);
    public DateTime FechaFin { get; set; } = DateTime.Today.AddDays(1);
    public List<ReporteConsumoRepuestoViewModel> ConsumoRepuestos { get; set; } = new();
}
