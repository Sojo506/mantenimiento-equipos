namespace Web_Mantenimiento.Models.Repuestos;

public class RepuestoViewModel
{
    public string CodigoRepuesto { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public int Stock { get; set; }
    public int StockMinimo { get; set; }
    public decimal CostoUnitario { get; set; }
    public int IdEstado { get; set; }
    public string EstadoNombre { get; set; } = string.Empty;
    public bool BajoStockMinimo => Stock <= StockMinimo;
    public string RowVersion { get; set; } = string.Empty;
}
