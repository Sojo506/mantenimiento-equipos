using System.ComponentModel.DataAnnotations;

namespace Web_Mantenimiento.Models.Ordenes.Acciones;

public class AsignarRepuestoOrdenViewModel
{
    public int Numero { get; set; }

    [Required(ErrorMessage = "Debe seleccionar un repuesto.")]
    [Display(Name = "Repuesto")]
    public string CodigoRepuesto { get; set; } = string.Empty;

    [Range(1, 1000, ErrorMessage = "La cantidad debe ser mayor a 0.")]
    public int Cantidad { get; set; } = 1;

    public string? RowVersion { get; set; }
}
