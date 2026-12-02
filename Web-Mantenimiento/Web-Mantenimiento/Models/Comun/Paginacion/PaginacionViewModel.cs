namespace Web_Mantenimiento.Models.Comun.Paginacion;

public class PaginacionViewModel
{
    public PaginacionMeta Meta { get; set; } = new();
    public string? Busqueda { get; set; }
    public string? OrdenarPor { get; set; }
    public string Accion { get; set; } = "Index";

    public Dictionary<string, string> Filtros { get; set; } = new();
    public string? Controlador { get; set; }
}
