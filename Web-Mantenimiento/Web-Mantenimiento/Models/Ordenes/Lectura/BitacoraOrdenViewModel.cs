namespace Web_Mantenimiento.Models.Ordenes.Lectura;

public class BitacoraOrdenViewModel
{
    public int IdBitacora { get; set; }
    public int Numero { get; set; }
    public string Identificacion { get; set; } = string.Empty;
    public string NombreUsuario { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public string EstadoAnterior { get; set; } = string.Empty;
    public string EstadoNuevo { get; set; } = string.Empty;
    public string Comentario { get; set; } = string.Empty;
}
