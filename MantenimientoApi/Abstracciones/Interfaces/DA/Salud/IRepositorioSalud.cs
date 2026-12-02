namespace Abstracciones.Interfaces.DA.Salud;

public interface IRepositorioSalud
{
    Task<bool> VerificarConexionAsync(
        CancellationToken cancellationToken = default);
}