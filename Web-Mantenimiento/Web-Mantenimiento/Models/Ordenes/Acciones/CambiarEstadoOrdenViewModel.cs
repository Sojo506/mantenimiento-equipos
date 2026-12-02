using System.ComponentModel.DataAnnotations;

namespace Web_Mantenimiento.Models.Ordenes.Acciones;

public class CambiarEstadoOrdenViewModel
{
    public int Numero { get; set; }

    [Range(7, 12, ErrorMessage = "Seleccione un estado válido.")]
    [Display(Name = "Nuevo estado")]
    public int NuevoEstado { get; set; }

    [Required(ErrorMessage = "El comentario es obligatorio.")]
    [StringLength(500, MinimumLength = 3, ErrorMessage = "El comentario debe tener entre 3 y 500 caracteres.")]
    public string Comentario { get; set; } = string.Empty;

    [Range(0, 1000, ErrorMessage = "El tiempo invertido debe ser mayor o igual a 0.")]
    [Display(Name = "Tiempo invertido final (horas)")]
    public decimal? TiempoInvertidoFinal { get; set; }

    [Display(Name = "Cierre sin repuestos")]
    public bool SinRepuestos { get; set; }

    [Display(Name = "Justificación sin repuestos")]
    public string? JustificacionSinRepuestos { get; set; }

    [Required]
    public string RowVersion { get; set; } = string.Empty;
}
