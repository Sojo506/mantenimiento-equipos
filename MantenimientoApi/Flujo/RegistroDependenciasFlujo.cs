using Abstracciones.Interfaces.Flujo.Auth;
using Abstracciones.Interfaces.Flujo.Catalogos;
using Abstracciones.Interfaces.Flujo.Equipos;
using Abstracciones.Interfaces.Flujo.Fallas;
using Abstracciones.Interfaces.Flujo.Ordenes;
using Abstracciones.Interfaces.Flujo.Planes;
using Abstracciones.Interfaces.Flujo.Procesos;
using Abstracciones.Interfaces.Flujo.Reportes;
using Abstracciones.Interfaces.Flujo.Repuestos;
using Abstracciones.Interfaces.Flujo.Salud;
using Abstracciones.Interfaces.Flujo.Tablero;
using Abstracciones.Interfaces.Flujo.Usuarios;
using Abstracciones.Interfaces.Seguridad;
using Flujo.Servicios.Auth;
using Flujo.Servicios.Catalogos;
using Flujo.Servicios.Equipos;
using Flujo.Servicios.Fallas;
using Flujo.Servicios.Ordenes;
using Flujo.Servicios.Planes;
using Flujo.Servicios.Procesos;
using Flujo.Servicios.Reportes;
using Flujo.Servicios.Repuestos;
using Flujo.Servicios.Salud;
using Flujo.Servicios.Seguridad;
using Flujo.Servicios.Tablero;
using Flujo.Servicios.Usuarios;
using Abstracciones.Configuracion;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Flujo;

/// <summary>
/// Métodos de extensión para registrar los servicios de lógica de negocio de la capa Flujo.
/// </summary>
public static class RegistroDependenciasFlujo
{
    public static IServiceCollection AgregarCapaFlujo(this IServiceCollection services, IConfiguration configuration)
    {
        // Configuración fuertemente tipada del patrón Options para umbrales y plazos de reglas
        services.Configure<ReglasNegocioOptions>(configuration.GetSection(ReglasNegocioOptions.Seccion));

        // Servicios de negocio con ciclo de vida Scoped: viven por solicitud HTTP y coordinan con repositorios Scoped.
        services.AddScoped<IServicioEquipo, ServicioEquipo>();
        services.AddScoped<IServicioRepuesto, ServicioRepuesto>();
        services.AddScoped<IServicioOrdenDeTrabajo, ServicioOrdenDeTrabajo>();
        services.AddScoped<IServicioCatalogos, ServicioCatalogos>();

        services.AddScoped<IServicioUsuario, ServicioUsuario>();
        services.AddScoped<IAuthServicio, AuthServicio>();
        services.AddScoped<IServicioTablero, ServicioTablero>();
        services.AddScoped<IServicioSalud, ServicioSalud>();
        services.AddScoped<IServicioPlanMantenimiento, ServicioPlanMantenimiento>();
        services.AddScoped<IServicioProcesoAutomatico, ServicioProcesoAutomatico>();
        services.AddScoped<IServicioFalla, ServicioFalla>();
        services.AddScoped<IServicioPrediccionFalla, ServicioPrediccionFalla>();
        services.AddScoped<IServicioReportes, ServicioReportes>();

        // Servicio de hashing con ciclo de vida Singleton: sin estado mutable, seguro para concurrencia entre hilos.
        services.AddSingleton<IServicioPasswordHasher, ServicioPasswordHasher>();

        return services;
    }
}