namespace CalculoOrden.Api.Seguridad;

public sealed class FiltroClaveInternaMiddleware
{
    private readonly RequestDelegate _siguiente;
    //private readonly IConfiguration _configuracion;
    private readonly ILogger<FiltroClaveInternaMiddleware> _logger;

    public FiltroClaveInternaMiddleware(
        RequestDelegate siguiente,
        IConfiguration configuracion,
        ILogger<FiltroClaveInternaMiddleware> logger)
    {
        _siguiente = siguiente;
        //_configuracion = configuracion;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext contexto)
    {
        if (contexto.Request.Path.StartsWithSegments("/interno/salud", StringComparison.OrdinalIgnoreCase))
        {
            await _siguiente(contexto);
            return;
        }

        var nombreCabecera = Environment.GetEnvironmentVariable("NOMBRE-CABECERA-CLAVE") ?? "X-Clave-Interna";
        var valorEsperado = Environment.GetEnvironmentVariable("VALOR-CABECERA-CLAVE");

        if (string.IsNullOrWhiteSpace(valorEsperado))
        {
            _logger.LogError("Seguridad interna no configurada.");
            contexto.Response.StatusCode = StatusCodes.Status500InternalServerError;
            return;
        }

        if (!contexto.Request.Headers.TryGetValue(nombreCabecera, out var recibido) ||
            !string.Equals(recibido.ToString(), valorEsperado, StringComparison.Ordinal))
        {
            contexto.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await contexto.Response.WriteAsJsonAsync(new
            {
                mensaje = "No autorizado para el servicio interno."
            });
            return;
        }

        await _siguiente(contexto);
    }
}
