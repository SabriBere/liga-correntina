# Revisión: resultados-y-partidos (dotnet)

## Resumen
Las 2 historias y los 4 criterios se cumplen en el código. Hay un cambio fuera del alcance de la spec (Swagger UI). Los tests dejan sin cubrir varios casos borde y T3 no se puede verificar. El revisor no pudo correr los tests; revisó solo los archivos.

## Criterios
| ID | Estado | Test | Código |
|---|---|---|---|
| CA-1 / HU-1 | Cumple | `dotnet/tests/Liga.Api.Tests/PartidosTests.cs:11` | `dotnet/src/Liga.Api/Program.cs:44-56` |
| CA-2 | Cumple, test parcial | `PartidosTests.cs:24` y `:34` (equipo inexistente, goles negativos) | `Program.cs:71-76` |
| CA-3 / HU-2 | Cumple, test débil | `PartidosTests.cs:44` | `Program.cs:58-67` |
| CA-4 | Cumple | `PartidosTests.cs:52` | `Program.cs:60-61` |

- **E2E:** `PartidosTests.cs:61` cubre HU-1 y HU-2 con un solo test, como pide el README. `tasks.md:T4` pide uno por historia, así que no coincide.
- **CA-3:** los datos semilla ya vienen ordenados por fecha. El test pasaría igual sin `OrderBy` (`Program.cs:63`).

## Incumplimientos y desajustes
- **Fuera de alcance:** `Program.cs:8` agrega `UseSwaggerUI`, y el README (línea 32) y el `csproj` también. `spec.md:36` lo declara fuera de alcance y `plan.md:10` no lo menciona. El estándar `dotnet.md:49-50` y la excepción de paquetes sí lo permiten, pero la spec y el plan quedaron desactualizados.
- **Textos mágicos:** `Program.cs:47` ("Partido inválido") y `Program.cs:61` ("Equipo inexistente") van como literales. El `0` de `Program.cs:73` también es un número mágico, aunque menor. `general.md:29` pide constantes con nombre.
- **WithName faltante:** `GET /equipos` (`Program.cs:42`) no tiene `.WithName` ni `.Produces`. `dotnet.md:48` pide que cada endpoint los declare. El endpoint es anterior a la tarea.
- **Un test por criterio:** CA-2 tiene dos tests (`PartidosTests.cs:24` y `:34`). `general.md:36` pide uno por criterio. Es defendible porque cubre dos ramas.
- **Dependencia de datos:** CA-1 asume `Id > 12` (`PartidosTests.cs:19`) y depende de los datos semilla.

Límites, con resultado OK:
- Archivo: 85 de 150 líneas.
- Endpoints: POST 13 y GET 10, de 15 como máximo.
- Función: `EsPartidoValido` tiene 6 líneas, de 20 como máximo.
- Anidamiento y parámetros: dentro del límite.
- Nombres: PascalCase, camelCase y tests `CA1_...` correctos.
- Records inmutables con `int?` para goles.
- Records en `Program.cs`: permitido por el README.

## Casos borde sin test
- `local == visitante`.
- `fecha < 1`.
- Goles faltantes (`null`) en el body, que el plan marca como riesgo.
- `visitante` inexistente.
- Equipo existente sin partidos, que debe dar `200 []`. Con los datos semilla no hay uno, así que no se puede probar sin cambiar los datos.
- Pendientes con goles `null` en el GET. El test no lo afirma.

## Otros puntos
- **T3 (prueba humana):** está marcada `[x]`, pero no hay evidencia de que se marcó antes de escribir el E2E. Hay que confirmarlo con la persona.
- **Código solo para tests:** no encontré ninguno. `public partial class Program;` (`Program.cs:84`) es necesario para `WebApplicationFactory`.
- **Cabecera `Location`:** `Program.cs:52` agrega `/equipos/{local}/partidos`, que la spec no pide. Es inofensivo.

## Recomendaciones
1. Actualizar spec y plan para incluir Swagger UI, o quitar la línea 8 de `Program.cs`.
2. Agregar tests para `local == visitante`, `fecha < 1`, goles `null` y pendientes con goles `null`.
3. Reforzar CA-3 con un orden que no sea el de inserción. Por ejemplo, cargar un partido con `fecha` menor y comprobar su posición.
4. Extraer los textos y el `0` a constantes.
5. Alinear T4 en `tasks.md` con el README (un solo E2E).
