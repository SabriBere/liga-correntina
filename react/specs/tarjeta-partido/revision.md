# Revisión: tarjeta-partido (react)

## Resumen
Los 4 CA y las 2 HU están cubiertos por tests y código. El E2E es uno solo, como piden README y general.md. Hay 3 incumplimientos menores de estándares (textos mágicos, un caso en el límite de líneas), 1 cambio fuera del módulo y varios casos borde sin test. El revisor no corrió `npm test` ni `npm run e2e`: la revisión es solo de lectura. El orden de T3 (prueba humana antes de los E2E) no se puede verificar desde los archivos; solo consta que está marcada `[x]`.

## Criterios
| ID | Estado | Test | Código |
|---|---|---|---|
| CA-1 (Ganó local + `<strong>`) | Cumplido | `TarjetaPartido.test.tsx:21` | `TarjetaPartido.tsx:21,34,38` |
| CA-2 (Empate, sin resaltado) | Cumplido | `TarjetaPartido.test.tsx:28` | `TarjetaPartido.tsx:12,40` |
| CA-3 (Por jugar, sin goles ni ganador) | Cumplido | `TarjetaPartido.test.tsx:35` | `TarjetaPartido.tsx:11,35,41` |
| CA-4 (12 tarjetas / vacío) | Cumplido | `App.test.tsx:6` y `App.test.tsx:14` | `App.tsx:14-24` |
| HU-1 | Cumplida | E2E `partidos.spec.ts:3` (`Ganó Camba Cuá FC`, partido 1 del JSON) | n/a |
| HU-2 | Cumplida | E2E `partidos.spec.ts:3` (12 ítems y el último "Por jugar") | n/a |

## Incumplimientos de estándares
- Textos mágicos (general.md y react.md, "Accesibilidad y textos"):
  - `TarjetaPartido.tsx:35` tiene `'vs'` literal.
  - `TarjetaPartido.tsx:32` tiene `Fecha` literal.
  - `App.tsx:17` tiene `aria-label="Partidos"` literal. El `<h1>` de `App.tsx:12` ya existía.
- `TarjetaPartido.tsx:24-44`: el componente tiene 21 líneas. El límite de función de general.md es 20, pero react.md fija 60 para componentes y gana el del módulo. Es aceptable; si se quiere cumplir igual, mover el marcador a una función.
- `TarjetaPartido.test.tsx:32`: usa `document.querySelector('strong')`. react.md pide buscar por rol/texto. Se puede usar `queryByText(..., { selector: 'strong' })`.
- `plan.md:15` dice "props máximo 5", pero react.md dice 4. El código usa 2, así que no hay impacto; solo hay que corregir el plan.
- Sí cumplen: `import type`, sin `any`, `key={partido.id}`, `ul` con `aria-label`, estado vacío, nombres sin tildes, booleanos `es*`, constantes `UPPER_SNAKE_CASE`, lógica pura fuera del componente, un solo E2E, y tests con ID de CA y orden AAA sin lógica.

## Fuera de alcance / código sin respaldo
- `git status` muestra `docs/estandares/react.md` modificado, fuera del módulo react. Hay que confirmar que fue intencional.
- `TarjetaPartido.tsx:17`: el fallback `?? id` no lo pide la spec, que asume datos válidos (`spec.md:18`), y ningún test lo cubre. No existe solo para que un test pase, pero es código sin respaldo.
- No encontró código que exista solo para hacer pasar un test.

## Casos borde sin test
- Gana el visitante: la rama `visitante` (`TarjetaPartido.tsx:13,39`) no tiene test, ni siquiera en el E2E.
- Goles `null` en uno solo de los dos: el plan lo lista como riesgo, pero no hay test.
- Id de equipo inexistente (fallback `?? id`).
- "Fecha N" y el marcador `Local G – G Visitante` no se verifican en ningún test (CA-3 solo comprueba la ausencia de "–").
- El orden del JSON de las tarjetas solo se comprueba parcialmente en el E2E (primero y último).

## Recomendaciones
1. Extraer `'vs'`, `Fecha` y `Partidos` a constantes.
2. Agregar tests para el visitante ganador y para el caso `null` parcial, o quitar el caso del plan.
3. Reemplazar `document.querySelector` en el test de CA-2.
4. Corregir "5" por "4" en `plan.md`.
5. Confirmar el cambio en `docs/estandares/react.md`.
