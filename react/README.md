# React: tarjeta de resultado

**Pedido:** "Quiero ver cada partido en una tarjeta, y que se note quién ganó."

- Datos: `src/data/partidos.json` y `src/data/equipos.json`.
- Dónde: un componente nuevo `src/components/TarjetaPartido.tsx`, mostrado en `src/App.tsx`.
- Ejemplo a seguir: `src/components/ListaEquipos.tsx` y su test.
- E2E: en `e2e/`.

El pedido está incompleto a propósito: descubrí qué falta decidir.

Probar a mano: `npm run dev`

## Implementado

- `TarjetaPartido` muestra "Fecha N", el marcador con los nombres de los equipos y quién ganó: ganador en negrita con "Ganó <equipo>", "Empate" o "Por jugar" si no se jugó.
- `App` muestra una tarjeta por partido en la lista "Partidos", o "No hay partidos todavía" si no hay.
- Probar: `npm run dev` y mirar la portada. Tests: `npm test`. E2E: `npm run e2e` (la primera vez, `npx playwright install chromium`).
