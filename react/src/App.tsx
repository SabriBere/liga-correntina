import { ListaEquipos } from './components/ListaEquipos'
import { TarjetaPartido } from './components/TarjetaPartido'
import equipos from './data/equipos.json'
import partidosIniciales from './data/partidos.json'
import type { Partido } from './types'

const TEXTO_SIN_PARTIDOS = 'No hay partidos todavía'
const ETIQUETA_PARTIDOS = 'Partidos'

export function App({ partidos = partidosIniciales }: { partidos?: Partido[] }) {
  return (
    <main>
      <h1>Liga Correntina</h1>
      <ListaEquipos equipos={equipos} />
      {partidos.length === 0 ? (
        <p>{TEXTO_SIN_PARTIDOS}</p>
      ) : (
        <ul aria-label={ETIQUETA_PARTIDOS}>
          {partidos.map((partido) => (
            <li key={partido.id}>
              <TarjetaPartido partido={partido} equipos={equipos} />
            </li>
          ))}
        </ul>
      )}
    </main>
  )
}
