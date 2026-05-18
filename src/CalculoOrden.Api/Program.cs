using System.Text.Json.Serialization;
using GestionOrden.ContratosInternos.Ordenes;
using CalculoOrden.Infrastructure;
using CalculoOrden.Api.Seguridad;
using CalculoOrden.Application;
using Microsoft.EntityFrameworkCore;
using CalculoOrden.Api.Extensions;

DotEnvExtensions.LoadDotEnv();

var constructor = WebApplication.CreateBuilder(args);

var cadenaLectura = Environment.GetEnvironmentVariable("DB-CONNECTION")
    ?? Environment.GetEnvironmentVariable("CATALOGO_CADENA_POSTGRES")
    ?? constructor.Configuration.GetConnectionString("Lectura")
    ?? throw new InvalidOperationException(
        "Configure PostgreSQL: ConnectionStrings:Lectura en appsettings o CATALOGO_CADENA_POSTGRES / CATALOGO_CADENA_POSTGRES_LECTURA.");

constructor.Logging.ClearProviders();
constructor.Logging.AddSimpleConsole(opciones =>
{
    opciones.TimestampFormat = "yyyy-MM-dd HH:mm:ss ";
    opciones.SingleLine = true;
});

constructor.Services.AddDbContext<LecturaContexto>(opciones =>
    opciones.UseNpgsql(cadenaLectura));

constructor.Services.AddScoped<ProcesadorValidacionOrden>();

constructor.Services.ConfigureHttpJsonOptions(opciones =>
{
    opciones.SerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    opciones.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
});

var aplicacion = constructor.Build();

aplicacion.UseMiddleware<FiltroClaveInternaMiddleware>();

aplicacion.MapGet("/interno/salud", () => Results.Ok(new { estado = "ok", servicio = "servicio-interno-ordenes" }))
    .WithName("SaludInterno")
    .WithTags("interno");

aplicacion.MapPost("/interno/ordenes/validar-y-calcular", async (
        SolicitudValidacionOrdenInterna solicitud,
        ProcesadorValidacionOrden procesador,
        CancellationToken cancelacion) =>
{
    var resultado = await procesador.ProcesarAsync(solicitud, cancelacion);
    return resultado.Exito
        ? Results.Ok(resultado)
        : Results.BadRequest(resultado);
})
    .WithName("ValidarYCalcularOrdenInterno")
    .WithTags("interno");

aplicacion.Run();

public partial class Program;