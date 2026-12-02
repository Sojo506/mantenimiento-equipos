using System.ComponentModel.DataAnnotations;

namespace Web_Mantenimiento.Models.Ordenes.Acciones;

public class CrearOrdenViewModel
{
    [Required(ErrorMessage = "Debe seleccionar un equipo.")]
    [Display(Name = "Equipo")]
    public string CodigoEquipo { get; set; } = string.Empty;

    [Display(Name = "Técnico asignado (opcional)")]
    public string? IdentificacionTecnico { get; set; }

    [Range(1, 2, ErrorMessage = "Debe seleccionar un tipo de orden.")]
    [Display(Name = "Tipo de orden")]
    public int IdTipoOrden { get; set; } = 2;

    [Required(ErrorMessage = "La prioridad es obligatoria.")]
    [RegularExpression("^(Baja|Media|Alta|Critica)$",
        ErrorMessage = "La prioridad debe ser Baja, Media, Alta o Critica.")]
    public string Prioridad { get; set; } = "Media";

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [StringLength(500, MinimumLength = 5, ErrorMessage = "La descripción debe tener entre 5 y 500 caracteres.")]
    [Display(Name = "Descripción del trabajo o falla")]
    public string Descripcion { get; set; } = string.Empty;
}
