namespace Web_Mantenimiento.Models.Planes;

public class PlanViewModel
{
    public int IdPlanMantenimiento { get; set; }
    public string CodigoEquipo { get; set; } = string.Empty;
    public string EquipoNombre { get; set; } = string.Empty;
    public int Frecuencia { get; set; }
    public DateTime ProximaFecha { get; set; }
    public int IdEstado { get; set; }
    public string EstadoNombre { get; set; } = string.Empty;
    public bool Vencido { get; set; }

    public int DiasParaProxima => (int)Math.Floor((ProximaFecha.Date - DateTime.Today).TotalDays);
}
