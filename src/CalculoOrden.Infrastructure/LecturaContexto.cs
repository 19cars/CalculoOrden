using Microsoft.EntityFrameworkCore;

namespace CalculoOrden.Infrastructure;

/// <summary>
/// Contexto de solo lectura alineado con las tablas creadas por la API principal.
/// </summary>
public sealed class LecturaContexto : DbContext
{
    public LecturaContexto(DbContextOptions<LecturaContexto> opciones) : base(opciones)
    {
        ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
    }

    public DbSet<ProductoLectura> Productos => Set<ProductoLectura>();

    protected override void OnModelCreating(ModelBuilder modelador)
    {
        modelador.Entity<ProductoLectura>(entidad =>
        {
            entidad.ToTable("Productos");
            entidad.HasKey(p => p.Id);
            entidad.Property(p => p.Nombre).HasMaxLength(200);
            entidad.Property(p => p.Precio).HasPrecision(18, 2);
            entidad.Property(p => p.FilaVersion).IsRowVersion();
        });
    }
}
