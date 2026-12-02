
using Abstracciones.Interfaces.DA.Salud;
using Abstracciones.Interfaces.Flujo.Salud;
namespace Flujo.Servicios.Salud;

public class ServicioSalud : IServicioSalud
{
    private readonly IRepositorioSalud _repositorioSalud;

    public ServicioSalud(IRepositorioSalud repositorioSalud)
    {
        _repositorioSalud = repositorioSalud;
    }

    public Task<bool> VerificarConexionAsync(
        CancellationToken cancellationToken = default)
    {
        return _repositorioSalud.VerificarConexionAsync(
            cancellationToken);
    }
}