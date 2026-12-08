# Plan: Tarjeta de partido

**Módulo:** react
**Spec:** `spec.md`

## Archivo de código
- `src/components/TarjetaPartido.tsx` (nuevo). `src/App.tsx` solo lo monta, como pide el README.

## Enfoque
- `TarjetaPartido` busca los nombres en `equipos`, calcula el resultado (local, visitante, empate o pendiente) y muestra el texto correspondiente.
- La función pura `obtenerResultado` vive dentro del mismo archivo, fuera del componente.
- `App({ partidos = partidosJson })` mapea los partidos a tarjetas dentro de un `<ul aria-label="Partidos">`; cada tarjeta es un `<li key={partido.id}>`. Si `partidos` está vacío, muestra el texto "No hay partidos todavía".

## Estándares que aplican
- Componente funcional, máximo 60 líneas; props máximo 4 (acá 2).
- `import type` para `Equipo` y `Partido`; sin `any`; `key` con `id`.
- Español sin tildes en identificadores; constantes en `UPPER_SNAKE_CASE` para los textos, incluido el del estado vacío.
- Estado vacío con mensaje explícito (react.md, Estados).
- Tests con Testing Library por rol/texto; E2E en `e2e/partidos.spec.ts`.

## Riesgos y casos borde
- Goles `null` solo en uno de los dos: tratarlo como pendiente.
- Dos tarjetas con el mismo equipo: los tests de `App` buscan dentro de la lista "Partidos", no en toda la página.
