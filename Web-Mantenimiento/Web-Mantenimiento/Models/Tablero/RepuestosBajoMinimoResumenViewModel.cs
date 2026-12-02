namespace Web_Mantenimiento.Models.Tablero;

public class RepuestosBajoMinimoResumenViewModel
{
    public int TotalCriticos { get; set; }
    public List<RepuestoBajoMinimoItemViewModel> Items { get; set; } = new();
}
