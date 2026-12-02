
using Web_Mantenimiento.Models.Comun.Paginacion;
namespace Web_Mantenimiento.Models.Repuestos;

public class RepuestoListadoViewModel
{
    public List<RepuestoViewModel> Repuestos { get; set; } = new();
    public PaginacionViewModel Paginacion { get; set; } = new();
    public string? Busqueda { get; set; }
    public string? OrdenarPor { get; set; }
    public bool SoloBajoMinimo { get; set; }
    public int TotalBajoMinimo { get; set; }
}
