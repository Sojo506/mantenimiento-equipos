namespace Web_Mantenimiento.Models.Comun.Paginacion;

public class ResultadoPaginado<T>
{
    public List<T> Items { get; set; } = new();
    public PaginacionMeta Paginacion { get; set; } = new();
}
