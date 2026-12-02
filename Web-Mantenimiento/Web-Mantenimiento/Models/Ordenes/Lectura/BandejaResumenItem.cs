namespace Web_Mantenimiento.Models.Ordenes.Lectura;

public class BandejaResumenItem
{
    public string Etiqueta { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public string Clase { get; set; } = "text-bg-secondary";
    public int? IdEstado { get; set; }
    public bool Vencidas { get; set; }
}
