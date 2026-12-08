import { render, screen, within } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import { App } from './App'

describe('App', () => {
  it('CA-4 muestra una tarjeta por cada uno de los 12 partidos', () => {
    render(<App />)

    const lista = screen.getByRole('list', { name: 'Partidos' })

    expect(within(lista).getAllByRole('listitem')).toHaveLength(12)
  })

  it('CA-4 sin partidos muestra No hay partidos todavía', () => {
    render(<App partidos={[]} />)

    expect(screen.getByText('No hay partidos todavía')).toBeInTheDocument()
    expect(screen.queryByRole('list', { name: 'Partidos' })).toBeNull()
  })
})
