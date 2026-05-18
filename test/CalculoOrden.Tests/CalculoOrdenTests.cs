using CalculoOrden.Application;
using CalculoOrden.Infrastructure;
using FluentAssertions;
using GestionOrden.ContratosInternos.Ordenes;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

public class ProcesadorValidacionOrdenTests : IDisposable
{
    private readonly LecturaContexto _contexto;
    private readonly ProcesadorValidacionOrden _sut; // System Under Test

    public ProcesadorValidacionOrdenTests()
    {
        // Configurar una base de datos en memoria con un nombre único por ejecución de test
        var options = new DbContextOptionsBuilder<LecturaContexto>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _contexto = new LecturaContexto(options);

        // Pasamos el DbContext real (en memoria) al servicio
        _sut = new ProcesadorValidacionOrden(_contexto);
    }

    // Se ejecuta automáticamente al finalizar cada test para limpiar la BD
    public void Dispose()
    {
        _contexto.Database.EnsureDeleted();
        _contexto.Dispose();
    }

    [Fact]
    public async Task ProcesarAsync_CuandoItemsEsNuloOVacio_DebeRetornarErrorOrdenSinItems()
    {
        // Arrange
        var solicitud = new SolicitudValidacionOrdenInterna(new List<ItemOrdenInterno>());

        // Act
        var resultado = await _sut.ProcesarAsync(solicitud, CancellationToken.None);

        // Assert
        resultado.Exito.Should().BeFalse();
        resultado.Errores.Should().ContainSingle();
        resultado.Errores.First().Codigo.Should().Be("ORDEN_SIN_ITEMS");
    }

    [Fact]
    public async Task ProcesarAsync_CuandoTodoEsValido_DebeAgruparProductosYCalcularTotalesCorrectamente()
    {
        // Arrange
        int productoId1 = 1;
        int productoId2 = 2;

        var solicitud = new SolicitudValidacionOrdenInterna(new List<ItemOrdenInterno>
        {
            new ItemOrdenInterno(productoId1, Cantidad: 2),
            new ItemOrdenInterno(productoId1, Cantidad: 3), // Sumará 5 unidades de ID 1
            new ItemOrdenInterno(productoId2, Cantidad: 1)  // 1 unidad de ID 2
        });

        _contexto.Productos.AddRange(new List<ProductoLectura>
        {
            new ProductoLectura { Id = productoId1, Nombre = "Mouse", Precio = 10.50m, Stock = 10, Activo = true },
            new ProductoLectura { Id = productoId2, Nombre = "Teclado", Precio = 25.00m, Stock = 5, Activo = true }
        });
        await _contexto.SaveChangesAsync();

        // Act
        var resultado = await _sut.ProcesarAsync(solicitud, CancellationToken.None);

        // Assert
        resultado.Exito.Should().BeTrue();
        resultado.Errores.Should().BeNull();
        resultado.Lineas.Should().HaveCount(2);

        // Validar Línea 1 (Agrupada por el GroupBy de tu servicio)
        var linea1 = resultado.Lineas.FirstOrDefault(l => l.ProductoId == productoId1);
        linea1.Should().NotBeNull();
        linea1!.Cantidad.Should().Be(5);
        linea1.Subtotal.Should().Be(52.50m); // 5 * 10.50

        // Validar Total General (52.50 + 25.00)
        resultado.Total.Should().Be(77.50m);
    }
}