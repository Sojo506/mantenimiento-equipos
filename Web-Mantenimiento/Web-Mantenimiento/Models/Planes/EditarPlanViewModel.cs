using System.ComponentModel.DataAnnotations;

namespace Web_Mantenimiento.Models.Planes;

public class EditarPlanViewModel
{
    public int IdPlanMantenimiento { get; set; }

    [Display(Name = "Equipo")]
    public string CodigoEquipo { get; set; } = string.Empty;

    public string EquipoNombre { get; set; } = string.Empty;

    [Range(1, 365, ErrorMessage = "La frecuencia debe estar entre 1 y 365 días.")]
    [Display(Name = "Frecuencia (días)")]
    public int Frecuencia { get; set; }

    [Required(ErrorMessage = "La próxima fecha es obligatoria.")]
    [DataType(DataType.Date)]
    [Display(Name = "Próxima fecha de mantenimiento")]
    public DateTime? ProximaFecha { get; set; }

    [Range(1, 2, ErrorMessage = "Seleccione un estado válido.")]
    [Display(Name = "Estado")]
    public int IdEstado { get; set; } = 1;
}
