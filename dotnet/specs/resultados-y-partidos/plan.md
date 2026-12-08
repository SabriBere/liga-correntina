# Plan: Resultados y partidos

**Módulo:** dotnet
**Spec:** `spec.md`

## Archivo de código
- `src/Liga.Api/Program.cs`

## Enfoque
- Agregar `AddOpenApi`/`MapOpenApi` y `UseSwaggerUI` (solo Development). Requieren los paquetes `Microsoft.AspNetCore.OpenApi` y `Swashbuckle.AspNetCore.SwaggerUI`, aprobados como excepción.
- `POST /partidos`: valida con una función auxiliar `ValidarPartido`, asigna `id = max + 1`, agrega a la lista y responde `Created`.
- `GET /equipos/{id}/partidos`: si no existe el equipo, `404`; si existe, filtra local o visitante y ordena por `fecha`.
- Request del POST como `record NuevoPartido`.

## Estándares que aplican
- Endpoint máximo 15 líneas; función máximo 20; archivo máximo 150.
- Español sin tildes en identificadores; constantes con nombre, sin números mágicos.
- `int?` para goles; records inmutables.
- Tests: `CA-n_frase`, un test por criterio, E2E con `[Trait("Category", "E2E")]`.

## Riesgos y casos borde
- Goles faltantes en el body: tienen que ser `int?` en `NuevoPartido` para detectarlos y responder `400`.
- `Program.cs` crece: vigilar el límite de 150 líneas.
- La lista en memoria se comparte entre tests; los tests no deben depender del orden.
