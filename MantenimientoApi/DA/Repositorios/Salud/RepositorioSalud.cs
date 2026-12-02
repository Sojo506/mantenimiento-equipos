using Abstracciones.Interfaces.DA.Salud;
using DA.Contexto;
using Microsoft.EntityFrameworkCore;

namespace DA.Repositorios.Salud;

public class RepositorioSalud : IRepositorioSalud
{
    private readonly MantenimientoDbContext _context;

    public RepositorioSalud(MantenimientoDbContext context)
    {
        _context = context;
    }

    public async Task<bool> VerificarConexionAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Database.CanConnectAsync(
            cancellationToken);
    }
}