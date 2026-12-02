namespace Web_Mantenimiento.Models.Tablero;

public class TableroResumenViewModel
{
    public List<EquipoPorEstadoViewModel> EquiposPorEstado { get; set; } = new();
    public List<OrdenPorPrioridadViewModel> OrdenesPorPrioridad { get; set; } = new();
    public RepuestosBajoMinimoResumenViewModel RepuestosBajoMinimo { get; set; } = new();
    public string? Error { get; set; }
}
