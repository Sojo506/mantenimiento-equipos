using System.ComponentModel.DataAnnotations;

namespace Web_Mantenimiento.Models.Ordenes.Acciones;

public class AtenderOrdenViewModel
{
    public int Numero { get; set; }

    [Range(7, 12)]
    public int NuevoEstado { get; set; }

    [Required]
    public string RowVersion { get; set; } = string.Empty;

    public string? Comentario { get; set; }
}
