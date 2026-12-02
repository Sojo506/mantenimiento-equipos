using System.ComponentModel.DataAnnotations;

namespace Web_Mantenimiento.Models.Planes;

public class CrearPlanViewModel
{
    [Required(ErrorMessage = "Debe seleccionar un equipo.")]
    [Display(Name = "Equipo")]
    public string CodigoEquipo { get; set; } = string.Empty;

    [Range(1, 365, ErrorMessage = "La frecuencia debe estar entre 1 y 365 días.")]
    [Display(Name = "Frecuencia (días)")]
    public int Frecuencia { get; set; } = 30;

    [Required(ErrorMessage = "La próxima fecha es obligatoria.")]
    [DataType(DataType.Date)]
    [Display(Name = "Próxima fecha de mantenimiento")]
    public DateTime? ProximaFecha { get; set; } = DateTime.Today.AddDays(30);
}
