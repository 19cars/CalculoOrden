# Catálogo y órdenes (Full Stack)

Solución de prueba técnica: **Angular** (frontend), **API principal .NET 8**, **servicio interno .NET 8** (HTTP) y **PostgreSQL** (Evolve para migraciones SQL, EF Core + Npgsql para acceso a datos). Los **rutas y nombres de endpoints** están en **español** (por ejemplo `api/categorias`, `interno/ordenes/validar-y-calcular`).

## Requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [PostgreSQL 14+](https://www.postgresql.org/download/) (servidor accesible en red o localhost)
- [Node.js 20+](https://nodejs.org/) y npm (para el frontend Angular)

## Puesta en marcha (localhost)

### 1) Servicio interno (puerto 5081)

En otra terminal:

```bash
cd CalculoOrden/src/CalculoOrden.Api
dotnet run
```

Debe quedar escuchando en `https://localhost:7076`. Protección: cabecera `X-Clave-Interna` (valor por defecto alineado con la API, configurable por `.env` / variables de entorno).

## Pruebas backend

```bash
cd CalculoOrden\test\CalculoOrden.Tests
dotnet test
```

## Seguridad y secretos

- **Servicio interno**: `ServicioInternoOrdenes:ValorClave` y cabecera `X-Clave-Interna` deben coincidir entre API e interno.
