import { expect, test } from '@playwright/test'

test('HU-1 y HU-2: la portada muestra una tarjeta por partido y marca al ganador', async ({ page }) => {
  await page.goto('/')

  const partidos = page.getByRole('list', { name: 'Partidos' }).getByRole('listitem')

  await expect(partidos).toHaveCount(12)
  await expect(partidos.first().getByText('Ganó Camba Cuá FC')).toBeVisible()
  await expect(partidos.last().getByText('Por jugar')).toBeVisible()
})
