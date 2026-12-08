# Estándares: dotnet/

Stack: .NET 10, ASP.NET Core 10, xUnit. Además de [general.md](general.md).

La API se crea desde cero en `dotnet/` (target `net10.0`).

## Nombres

| Qué | Formato | Ejemplo |
|---|---|---|
| Clases, records, métodos | `PascalCase` | `CalculadoraTabla` |
| Archivo | un tipo público = un archivo, mismo nombre | `Equipo.cs` |
| Variables locales y parámetros | `camelCase` | `golesLocal` |
| Campos privados | `_camelCase` | `_equipos` |
| Interfaces | `IPascalCase` | `IRepositorioEquipos` |
| Constantes | `PascalCase` | `MaxEquipos` |
| Métodos async | sufijo `Async` | `ObtenerEquiposAsync` |
| Tests (clase) | `<Tema>Tests` | `EquiposTests` |
| Tests (método) | `Frase_con_guiones_bajos` con ID | `CA1_devuelve_los_8_equipos` |
| Rutas | plural, minúscula | `/equipos` |

## Arquitectura

```
src/Liga.Api/
  Program.cs        arranque y registro de endpoints
  Modelos/          records de dominio (Equipo, Partido)
  Endpoints/        un archivo por recurso: `EquiposEndpoints.cs`
tests/Liga.Api.Tests/
```

- Si el README del módulo indica en qué archivo va el código, gana el README (por ejemplo `Program.cs`).
- Minimal API. Cada recurso expone `MapEquipos(this WebApplication app)`.
- `Program.cs` arma y registra. Si el README del módulo lo pide, también aloja los endpoints de la tarea.
- Modelos como `record` inmutables.
- Nullable activo: `int?` para goles de partidos sin jugar, nunca `-1`.
- Sin dependencias NuGet nuevas.

## Datos

- Sin base de datos: los datos viven en memoria, en colecciones declaradas en `Program.cs`.
- Si hay dos usos reales, se extrae a una interfaz registrada como `Singleton`.
- Los datos se pierden al reiniciar la API; es esperado.

## OpenAPI

- Usar el soporte de OpenAPI de .NET 10: `builder.Services.AddOpenApi()` y `app.MapOpenApi()` (solo en Development).
- Cada endpoint declara `.WithName(...)`, `.Produces<T>(...)` y `.ProducesProblem(...)` para los errores, así el documento queda completo.
- Para probar a mano se usa Swagger UI en `/swagger` (solo en Development), con `UseSwaggerUI` apuntando a `/openapi/v1.json`.
- Paquetes permitidos para esto: `Microsoft.AspNetCore.OpenApi` y `Swashbuckle.AspNetCore.SwaggerUI`. Es la excepción a "sin dependencias NuGet nuevas"; no se agregan otros.

## Límites propios

- Endpoint (lambda o método): máximo 15 líneas.
- Clase: máximo 120 líneas.

## Tests

- xUnit + `WebApplicationFactory<Program>`.
- E2E marcado `[Trait("Category", "E2E")]`.
- Comandos: `dotnet test --filter "Category!=E2E"` y `dotnet test --filter "Category=E2E"`.
