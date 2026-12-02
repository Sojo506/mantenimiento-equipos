using System.ComponentModel.DataAnnotations;

namespace Web_Mantenimiento.Models.Repuestos;

public class ActualizarRepuestoViewModel
{
    [Display(Name = "Código de repuesto")]
    public string CodigoRepuesto { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre del repuesto es obligatorio.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Range(0, 100000, ErrorMessage = "El stock no puede ser negativo.")]
    public int Stock { get; set; }

    [Range(0, 10000, ErrorMessage = "El stock mínimo no puede ser negativo.")]
    [Display(Name = "Stock mínimo")]
    public int StockMinimo { get; set; }

    [Range(0.01, 1000000.00, ErrorMessage = "El costo unitario debe ser mayor a 0.")]
    [Display(Name = "Costo unitario")]
    public decimal CostoUnitario { get; set; }

    [Range(1, 2, ErrorMessage = "Seleccione un estado válido.")]
    [Display(Name = "Estado")]
    public int IdEstado { get; set; }

    [Required(ErrorMessage = "El token de concurrencia es obligatorio.")]
    public string RowVersion { get; set; } = string.Empty;
}
