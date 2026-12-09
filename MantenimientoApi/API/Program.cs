
using Abstracciones.Interfaces.Flujo.Procesos;
using Abstracciones.Interfaces.Flujo.Salud;
using Abstracciones.Interfaces.Flujo.Tablero;
using API.Middleware;
using API.Restricciones;
using API.Trabajos;
using DA;
using Flujo;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Scalar.AspNetCore;
using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// CONTROLADORES Y JSON
// ==========================================

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            ReferenceHandler.IgnoreCycles;

        options.JsonSerializerOptions.DefaultIgnoreCondition =
            JsonIgnoreCondition.WhenWritingNull;
    });

// ==========================================
// CONFIGURACIÓN DE RUTAS
// ==========================================

builder.Services.Configure<RouteOptions>(options =>
{
    options.ConstraintMap.Add(
        "codigoRuta",
        typeof(CodigoRutaConstraint));
});

// ==========================================
// MANEJO GLOBAL DE ERRORES
// ==========================================

builder.Services.AddExceptionHandler<ManejadorExcepcionesGlobal>();
builder.Services.AddProblemDetails();

// ==========================================
// CORS
// ==========================================

builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirTodo", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod()
              .WithExposedHeaders("X-Pagination", "ETag");
    });
});

// ==========================================
// CONFIGURACIÓN JWT
// ==========================================

var jwtSettings = builder.Configuration.GetSection("JwtSettings");

var secretKey = jwtSettings["SecretKey"];
var issuer = jwtSettings["Issuer"];
var audience = jwtSettings["Audience"];

if (string.IsNullOrWhiteSpace(secretKey))
{
    throw new InvalidOperationException(
        "No se encontró JwtSettings:SecretKey en la configuración.");
}

if (Encoding.UTF8.GetByteCount(secretKey) < 32)
{
    throw new InvalidOperationException(
        "La clave JWT debe tener al menos 32 bytes.");
}

if (string.IsNullOrWhiteSpace(issuer))
{
    throw new InvalidOperationException(
        "No se encontró JwtSettings:Issuer en la configuración.");
}

if (string.IsNullOrWhiteSpace(audience))
{
    throw new InvalidOperationException(
        "No se encontró JwtSettings:Audience en la configuración.");
}

var signingKey = new SymmetricSecurityKey(
    Encoding.UTF8.GetBytes(secretKey));

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme =
        JwtBearerDefaults.AuthenticationScheme;

    options.DefaultChallengeScheme =
        JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = issuer,

        ValidateAudience = true,
        ValidAudience = audience,

        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = signingKey,

        RoleClaimType = ClaimTypes.Role,
        NameClaimType = ClaimTypes.Name,

        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// ==========================================
// CONFIGURACIÓN OPENAPI
// ==========================================

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Components ??= new OpenApiComponents();

        document.Components.SecuritySchemes ??=
            new Dictionary<string, IOpenApiSecurityScheme>();

        var bearerScheme = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Ingresa el token JWT."
        };

        document.Components.SecuritySchemes["Bearer"] = bearerScheme;

        return Task.CompletedTask;
    });
});

// ==========================================
// REGISTRO DE CAPAS
// ==========================================

builder.Services.AgregarCapaDatos(builder.Configuration);
builder.Services.AgregarCapaFlujo(builder.Configuration);

builder.Services.AddHostedService<ProcesadorReglasAutomaticas>();

// ==========================================
// CONSTRUCCIÓN DE LA APLICACIÓN
// ==========================================

var app = builder.Build();

// ==========================================
// MIDDLEWARE
// ==========================================

app.UseExceptionHandler();
app.UseStatusCodePages();

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseCors("PermitirTodo");

// ==========================================
// OPENAPI Y SCALAR
// ==========================================

app.MapOpenApi();

app.MapScalarApiReference(options =>
{
    options.WithTitle("Mantenimiento API — Sistema de Gestión")
           .WithTheme(ScalarTheme.DeepSpace);
});


// ==========================================
// AUTENTICACIÓN Y AUTORIZACIÓN
// ==========================================

app.UseAuthentication();
app.UseAuthorization();

// ==========================================
// MINIMAL APIS (MapGet / MapPost)
// ==========================================

var minimalApi = app.MapGroup("/api/minimal")
    .WithTags("Minimal APIs");

minimalApi.MapGet("/salud", async (
        IServicioSalud servicioSalud,
        IWebHostEnvironment environment,
        CancellationToken cancellationToken) =>
    {
        bool baseDatosConectada = await servicioSalud.VerificarConexionAsync(cancellationToken);
        return Results.Ok(new
        {
            Estado = "Operativo",
            BaseDatos = baseDatosConectada ? "Conectada" : "Desconectada",
            FechaUtc = DateTime.UtcNow,
            Entorno = environment.EnvironmentName
        });
    })
    .AllowAnonymous()
    .WithSummary("Estado público del sistema (Minimal API)");

minimalApi.MapGet("/tablero/equipos-por-estado", async (
        IServicioTablero servicioTablero,
        CancellationToken cancellationToken) =>
        Results.Ok(await servicioTablero.ObtenerEquiposPorEstadoAsync(cancellationToken)))
    .RequireAuthorization()
    .WithSummary("Equipos agrupados por estado (Minimal API)");

minimalApi.MapGet("/tablero/ordenes-por-prioridad", async (
        IServicioTablero servicioTablero,
        CancellationToken cancellationToken) =>
        Results.Ok(await servicioTablero.ObtenerOrdenesPorPrioridadAsync(cancellationToken)))
    .RequireAuthorization()
    .WithSummary("Órdenes abiertas por prioridad (Minimal API)");

minimalApi.MapPost("/procesos/reglas-automaticas", async (
        IServicioProcesoAutomatico servicioProceso,
        CancellationToken cancellationToken) =>
        Results.Ok(await servicioProceso.EjecutarAsync(cancellationToken)))
    .RequireAuthorization(policy => policy.RequireRole("Administrador", "Supervisor"))
    .WithSummary("Ejecución inmediata de reglas automáticas RN-01/RN-06 (Minimal API)");

// ==========================================
// CONTROLADORES
// ==========================================

app.MapControllers();

// ==========================================
// INICIO
// ==========================================

app.Run();

public partial class Program { }
