
using Web_Mantenimiento.Models.Comun.Paginacion;
namespace Web_Mantenimiento.Models.Planes;

public class PlanListadoViewModel
{
    public List<PlanViewModel> Planes { get; set; } = new();
    public PaginacionViewModel Paginacion { get; set; } = new();
    public string? Busqueda { get; set; }
    public string? OrdenarPor { get; set; }
    public int? IdEstado { get; set; }
    public bool SoloVencidos { get; set; }
}
