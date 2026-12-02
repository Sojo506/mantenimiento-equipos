using System.Text.Json.Serialization;

namespace Web_Mantenimiento.Models.Auth;

public class ApiLoginResponse
{
    [JsonPropertyName("mensaje")]
    public string Mensaje { get; set; } = string.Empty;

    [JsonPropertyName("token")]
    public string Token { get; set; } = string.Empty;

    [JsonPropertyName("tipoToken")]
    public string TipoToken { get; set; } = string.Empty;

    [JsonPropertyName("expiracion")]
    public DateTime Expiracion { get; set; }

    [JsonPropertyName("usuario")]
    public UsuarioSesion Usuario { get; set; } = new();
}
