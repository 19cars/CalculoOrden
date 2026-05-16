namespace CalculoOrden.Infrastructure.Contratos;

public sealed record LineaOrdenCalculada(
    int ProductoId,
    string NombreProducto,
    decimal PrecioUnitario,
    int Cantidad,
    decimal Subtotal);
