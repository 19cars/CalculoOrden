namespace CalculoOrden.Infrastructure;

public sealed class ProductoLectura
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    public bool Activo { get; set; }
    public byte[] FilaVersion { get; set; } = Array.Empty<byte>();
}
