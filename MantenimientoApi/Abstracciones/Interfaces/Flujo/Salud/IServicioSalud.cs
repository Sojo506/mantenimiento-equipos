namespace Abstracciones.Interfaces.Flujo.Salud;

public interface IServicioSalud
{
    Task<bool> VerificarConexionAsync(
        CancellationToken cancellationToken = default);
}