
using Web_Mantenimiento.Models.Comun.Paginacion;
namespace Web_Mantenimiento.Models.Equipos;

public class EquipoListadoViewModel
{
    public List<EquipoViewModel> Equipos { get; set; } = new();
    public PaginacionViewModel Paginacion { get; set; } = new();
    public string? Busqueda { get; set; }
    public string? OrdenarPor { get; set; }
}
