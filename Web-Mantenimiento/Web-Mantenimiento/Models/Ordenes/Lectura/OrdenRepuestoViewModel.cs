namespace Web_Mantenimiento.Models.Ordenes.Lectura;

public class OrdenRepuestoViewModel
{
    public string CodigoRepuesto { get; set; } = string.Empty;
    public string NombreRepuesto { get; set; } = string.Empty;
    public int CantidadUsada { get; set; }
    public decimal CostoAplicado { get; set; }
    public decimal Subtotal => CantidadUsada * CostoAplicado;
}
