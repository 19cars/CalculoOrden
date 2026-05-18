using GestionOrden.ContratosInternos.Ordenes;
using CalculoOrden.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace CalculoOrden.Application;

public sealed class ProcesadorValidacionOrden
{
    private readonly LecturaContexto _lectura;

    public ProcesadorValidacionOrden(LecturaContexto lectura) => _lectura = lectura;

    public async Task<RespuestaValidacionOrdenInterna> ProcesarAsync(
        SolicitudValidacionOrdenInterna solicitud,
        CancellationToken cancelacion)
    {
        var errores = new List<ErrorNegocioInterno>();

        if (solicitud.Items is null || solicitud.Items.Count == 0)
        {
            errores.Add(new ErrorNegocioInterno("ORDEN_SIN_ITEMS", "No se puede registrar una orden sin ítems.", null));
            return new RespuestaValidacionOrdenInterna(false, null, 0, errores);
        }

        var agregados = solicitud.Items
            .GroupBy(i => i.ProductoId)
            .Select(g => new ItemOrdenInterno(g.Key, g.Sum(x => x.Cantidad)))
            .ToList();

        foreach (var item in agregados)
        {
            if (item.Cantidad <= 0)
            {
                errores.Add(new ErrorNegocioInterno(
                    "CANTIDAD_INVALIDA",
                    "La cantidad debe ser mayor que cero.",
                    item.ProductoId));
            }
        }

        if (errores.Count > 0)
        {
            return new RespuestaValidacionOrdenInterna(false, null, 0, errores);
        }

        var ids = agregados.Select(a => a.ProductoId).Distinct().ToList();
        var productos = await _lectura.Productos
            .Where(p => ids.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, cancelacion);

        var lineas = new List<LineaOrdenCalculada>();
        foreach (var item in agregados)
        {
            if (!productos.TryGetValue(item.ProductoId, out var producto))
            {
                errores.Add(new ErrorNegocioInterno("PRODUCTO_NO_EXISTE", "El producto no existe.", item.ProductoId));
                continue;
            }

            if (!producto.Activo)
            {
                errores.Add(new ErrorNegocioInterno("PRODUCTO_INACTIVO", "El producto está desactivado.", item.ProductoId));
                continue;
            }

            if (producto.Stock < item.Cantidad)
            {
                errores.Add(new ErrorNegocioInterno(
                    "STOCK_INSUFICIENTE",
                    $"Stock insuficiente para el producto '{producto.Nombre}'. Disponible: {producto.Stock}, solicitado: {item.Cantidad}.",
                    item.ProductoId));
                continue;
            }

            var subtotal = Math.Round(producto.Precio * item.Cantidad, 2, MidpointRounding.AwayFromZero);
            lineas.Add(new LineaOrdenCalculada(
                producto.Id,
                producto.Nombre,
                producto.Precio,
                item.Cantidad,
                subtotal));
        }

        if (errores.Count > 0)
        {
            return new RespuestaValidacionOrdenInterna(false, null, 0, errores);
        }

        var total = Math.Round(lineas.Sum(l => l.Subtotal), 2, MidpointRounding.AwayFromZero);
        return new RespuestaValidacionOrdenInterna(true, lineas, total, null);
    }
}
