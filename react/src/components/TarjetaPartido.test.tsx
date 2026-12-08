import { render, screen } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import type { Equipo, Partido } from '../types'
import { TarjetaPartido } from './TarjetaPartido'

const EQUIPOS: Equipo[] = [
  { id: 'camba-cua', nombre: 'Camba Cuá FC' },
  { id: 'river', nombre: 'River Plate' },
]

const partido = (golesLocal: number | null, golesVisitante: number | null): Partido => ({
  id: 1,
  fecha: 1,
  local: 'camba-cua',
  visitante: 'river',
  golesLocal,
  golesVisitante,
})

describe('TarjetaPartido', () => {
  it('CA-1 marca al local como ganador con texto y negrita', () => {
    render(<TarjetaPartido partido={partido(2, 1)} equipos={EQUIPOS} />)

    expect(screen.getByText('Ganó Camba Cuá FC')).toBeInTheDocument()
    expect(screen.getByText('Camba Cuá FC', { selector: 'strong' })).toBeInTheDocument()
  })

  it('CA-2 muestra Empate y no resalta a ningún equipo', () => {
    render(<TarjetaPartido partido={partido(1, 1)} equipos={EQUIPOS} />)

    expect(screen.getByText('Empate')).toBeInTheDocument()
    expect(screen.queryByText(/Camba Cuá FC|River Plate/, { selector: 'strong' })).toBeNull()
  })

  it('CA-3 muestra Por jugar, sin goles ni ganador', () => {
    render(<TarjetaPartido partido={partido(null, null)} equipos={EQUIPOS} />)

    expect(screen.getByText('Por jugar')).toBeInTheDocument()
    expect(screen.queryByText(/Ganó|Empate|–/)).toBeNull()
  })
})
