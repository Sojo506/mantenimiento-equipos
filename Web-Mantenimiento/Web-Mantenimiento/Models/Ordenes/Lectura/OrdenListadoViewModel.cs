
using Web_Mantenimiento.Models.Comun.Paginacion;
namespace Web_Mantenimiento.Models.Ordenes.Lectura;

public class OrdenListadoViewModel
{
    public string Titulo { get; set; } = "Órdenes de Trabajo";
    public string Subtitulo { get; set; } = "Seguimiento y gestión de órdenes de mantenimiento";
    public string AccionActual { get; set; } = "Index";
    public List<OrdenViewModel> Ordenes { get; set; } = new();
    public PaginacionViewModel Paginacion { get; set; } = new();
    public string? Busqueda { get; set; }
    public string? OrdenarPor { get; set; }
    public int? IdEstado { get; set; }
    public string? Prioridad { get; set; }

    public bool Activas { get; set; }

    public bool Vencidas { get; set; }

    public List<BandejaResumenItem> Resumen { get; set; } = new();

    public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> Tecnicos { get; set; } = new();
}
