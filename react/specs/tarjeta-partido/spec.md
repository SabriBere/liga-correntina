# Tarjeta de partido

**Módulo:** react
**Estado:** implementada

## Problema
Quiero ver cada partido en una tarjeta, y que se note quién ganó.

## Decisiones
- `TarjetaPartido({ partido, equipos })` muestra el nombre del equipo, no el id.
- Contenido: "Fecha N" y la línea `Local G – G Visitante`.
- Ganador: su nombre va en `<strong>` y hay un texto "Ganó <nombre>" (no solo color).
- Empate: texto "Empate", sin equipo resaltado.
- Pendiente (goles `null`): texto "Por jugar", sin goles y sin ganador.
- `App` muestra las 12 tarjetas en el orden del JSON, en `<ul aria-label="Partidos">`, debajo de los equipos.
- Lista vacía: `App` muestra "No hay partidos todavía" en lugar de la lista (estándar de estados). `App` recibe `partidos` por prop, con el JSON como valor por defecto, para poder probarlo.
- Sin CSS ni librerías nuevas.
- Supuesto: los datos de `partidos.json` y `equipos.json` son válidos (todo id existe).

## Historias de usuario

| ID | Como | Quiero | Para |
|---|---|---|---|
| HU-1 | Hincha | Ver el resultado de un partido y quién ganó | Enterarme sin hacer cuentas |
| HU-2 | Hincha | Ver todos los partidos, incluso los pendientes | Seguir la fecha completa |

## Criterios de aceptación

| ID | Historia | Dado | Cuando | Entonces |
|---|---|---|---|---|
| CA-1 | HU-1 | Un partido jugado con más goles del local | Se muestra la tarjeta | Aparece "Ganó <local>" y su nombre está en `<strong>` |
| CA-2 | HU-1 | Un partido jugado con goles iguales | Se muestra la tarjeta | Aparece "Empate" y no hay ganador resaltado |
| CA-3 | HU-2 | Un partido con goles `null` | Se muestra la tarjeta | Aparece "Por jugar", sin goles ni ganador |
| CA-4 | HU-2 | La lista de partidos, con datos o vacía | Se abre la portada | Con los 12 partidos hay una tarjeta por partido en la lista "Partidos"; sin partidos aparece "No hay partidos todavía" |

## Fuera de alcance
- Filtrar o agrupar por fecha; ordenar.
- Carga y error: no aplican, los datos son un JSON local sin `fetch`.
- Estilos (CSS); escudos o imágenes.
- Tabla de posiciones; llamadas a la API de dotnet.
