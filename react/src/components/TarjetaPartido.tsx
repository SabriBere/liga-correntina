import type { Equipo, Partido } from '../types'

const TEXTO_GANO = 'Ganó'
const TEXTO_EMPATE = 'Empate'
const TEXTO_PENDIENTE = 'Por jugar'
const TEXTO_FECHA = 'Fecha'
const TEXTO_VERSUS = 'vs'
const SEPARADOR_GOLES = '–'

type Resultado = 'local' | 'visitante' | 'empate' | 'pendiente'

function obtenerResultado({ golesLocal, golesVisitante }: Partido): Resultado {
  if (golesLocal === null || golesVisitante === null) return 'pendiente'
  if (golesLocal === golesVisitante) return 'empate'
  return golesLocal > golesVisitante ? 'local' : 'visitante'
}

function buscarNombre(equipos: Equipo[], id: string) {
  return equipos.find((equipo) => equipo.id === id)?.nombre ?? id
}

function NombreEquipo({ nombre, esGanador }: { nombre: string; esGanador: boolean }) {
  return esGanador ? <strong>{nombre}</strong> : <span>{nombre}</span>
}

export function TarjetaPartido({ partido, equipos }: { partido: Partido; equipos: Equipo[] }) {
  const resultado = obtenerResultado(partido)
  const local = buscarNombre(equipos, partido.local)
  const visitante = buscarNombre(equipos, partido.visitante)
  const esPendiente = resultado === 'pendiente'

  return (
    <article>
      <p>{TEXTO_FECHA} {partido.fecha}</p>
      <p>
        <NombreEquipo nombre={local} esGanador={resultado === 'local'} />{' '}
        {esPendiente ? TEXTO_VERSUS : `${partido.golesLocal} ${SEPARADOR_GOLES} ${partido.golesVisitante}`}{' '}
        <NombreEquipo nombre={visitante} esGanador={resultado === 'visitante'} />
      </p>
      {resultado === 'local' && <p>{TEXTO_GANO} {local}</p>}
      {resultado === 'visitante' && <p>{TEXTO_GANO} {visitante}</p>}
      {resultado === 'empate' && <p>{TEXTO_EMPATE}</p>}
      {esPendiente && <p>{TEXTO_PENDIENTE}</p>}
    </article>
  )
}
