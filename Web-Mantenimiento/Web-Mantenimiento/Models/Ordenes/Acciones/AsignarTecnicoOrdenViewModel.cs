using System.ComponentModel.DataAnnotations;

namespace Web_Mantenimiento.Models.Ordenes.Acciones;

public class AsignarTecnicoOrdenViewModel
{
    public int Numero { get; set; }

    [Required(ErrorMessage = "Debe seleccionar un técnico.")]
    [Display(Name = "Técnico")]
    public string IdentificacionTecnico { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "El comentario no puede superar 500 caracteres.")]
    public string? Comentario { get; set; }

    [Required]
    public string RowVersion { get; set; } = string.Empty;

    public string? Volver { get; set; }
}
