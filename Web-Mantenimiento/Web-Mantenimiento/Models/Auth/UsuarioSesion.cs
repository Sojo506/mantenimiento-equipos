using System.Text.Json.Serialization;

namespace Web_Mantenimiento.Models.Auth;

public class UsuarioSesion
{
    [JsonPropertyName("identificacion")]
    public string Identificacion { get; set; } = string.Empty;

    [JsonPropertyName("correo")]
    public string Correo { get; set; } = string.Empty;

    [JsonPropertyName("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [JsonPropertyName("primerApellido")]
    public string PrimerApellido { get; set; } = string.Empty;

    [JsonPropertyName("segundoApellido")]
    public string SegundoApellido { get; set; } = string.Empty;

    [JsonPropertyName("rol")]
    public string Rol { get; set; } = string.Empty;
}
