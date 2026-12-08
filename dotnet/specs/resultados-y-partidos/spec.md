# Resultados y partidos

**Módulo:** dotnet
**Estado:** implementada

## Problema
Quiero cargar resultados y consultar los partidos de un equipo, con datos en memoria.

## Decisiones
- `POST /partidos` recibe `{ fecha, local, visitante, golesLocal, golesVisitante }` sin `id`; el servidor asigna el siguiente `id` y responde `201` con el partido.
- `400` si `local` o `visitante` no existen, son iguales, los goles faltan o son negativos, o `fecha < 1`.
- `GET /equipos/{id}/partidos`: partidos donde el equipo es local o visitante, ordenados por `fecha`, incluidos los pendientes (goles `null`).
- Equipo inexistente: `404`. Equipo sin partidos: `200` con `[]`.
- Supuesto: no se valida partido repetido (misma fecha y cruce).
- Swagger UI en `/swagger` (solo Development) para probar a mano; paquetes `Microsoft.AspNetCore.OpenApi` y `Swashbuckle.AspNetCore.SwaggerUI` aprobados como excepción.
- Todo en `Program.cs`; cada endpoint declara `.WithName`, `.Produces` y `.ProducesProblem`.

## Historias de usuario

| ID | Como | Quiero | Para |
|---|---|---|---|
| HU-1 | Organizador de la liga | Cargar el resultado de un partido | Registrar lo que pasó en la cancha |
| HU-2 | Hincha | Ver los partidos de un equipo | Seguir su campaña |

## Criterios de aceptación

| ID | Historia | Dado | Cuando | Entonces |
|---|---|---|---|---|
| CA-1 | HU-1 | Dos equipos distintos que existen | Hago `POST /partidos` con fecha y goles válidos | Responde `201` con el partido y un `id` nuevo |
| CA-2 | HU-1 | Un equipo que no existe, o goles negativos | Hago `POST /partidos` | Responde `400` |
| CA-3 | HU-2 | El equipo `camba-cua` | Hago `GET /equipos/camba-cua/partidos` | Devuelve sus partidos (local o visitante) ordenados por fecha |
| CA-4 | HU-2 | Un equipo que no existe | Hago `GET /equipos/nada/partidos` | Responde `404` |

## Fuera de alcance
- Editar o borrar partidos; CRUD de equipos.
- Validar partidos repetidos; tabla de posiciones.
- Otras UI de OpenAPI (Scalar); solo se agregó Swagger UI para probar a mano.
