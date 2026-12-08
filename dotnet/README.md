# .NET: resultados y partidos

**Pedido:** "Quiero cargar resultados y consultar los partidos de un equipo."

## Los 2 endpoints

| Endpoint | Para qué |
|---|---|
| `POST /partidos` | Cargar el resultado de un partido |
| `GET /equipos/{id}/partidos` | Ver los partidos de un equipo |

Forma de un partido:

```json
{ "id": 1, "fecha": 1, "local": "camba-cua", "visitante": "river", "golesLocal": 2, "golesVisitante": 1 }
```

Los datos se guardan en memoria.

- Dónde: los dos endpoints en `src/Liga.Api/Program.cs`.
- Ejemplo a seguir: `GET /equipos` y `tests/Liga.Api.Tests/EquiposTests.cs`.
- E2E: un test con `[Trait("Category", "E2E")]`. Una sola prueba: cargar un resultado y verlo al consultar el equipo.

El pedido está incompleto a propósito: descubrí qué falta decidir.

Probar a mano: `dotnet run --project src/Liga.Api` (puerto 5080)

## Implementado

- `POST /partidos`: carga un resultado (`fecha`, `local`, `visitante`, `golesLocal`, `golesVisitante`). Responde `201` con el partido y su `id`, o `400` si los datos son inválidos.
- `GET /equipos/{id}/partidos`: partidos del equipo ordenados por fecha, o `404` si no existe.
- OpenAPI en `/openapi/v1.json` y Swagger UI en `/swagger` (solo en Development). Paquetes `Microsoft.AspNetCore.OpenApi` y `Swashbuckle.AspNetCore.SwaggerUI` agregados como excepción aprobada.
- Probar: `dotnet run --project src/Liga.Api` y abrir `http://localhost:5080/swagger` o usar `curl`. Tests: `dotnet test --filter "Category!=E2E"` y `--filter "Category=E2E"`.
