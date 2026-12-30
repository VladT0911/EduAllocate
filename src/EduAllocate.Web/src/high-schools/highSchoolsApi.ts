import type { ConfigurationFormData, FormTarget, HighSchool } from './highSchool'

export async function getHighSchools(): Promise<HighSchool[]> {
  const response = await fetch('/api/high-schools')

  if (!response.ok) {
    throw new Error(`Loading high schools failed: ${response.status}`)
  }

  return response.json()
}

export async function saveConfiguration(target: FormTarget, data: ConfigurationFormData): Promise<string | null> {
  const response = await fetch(target.url, {
    method: target.method,
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(data),
  })

  return response.ok ? null : readError(response)
}

export async function deleteConfiguration(url: string): Promise<string | null> {
  const response = await fetch(url, { method: 'DELETE' })
  return response.ok ? null : readError(response)
}

async function readError(response: Response): Promise<string> {
  if (response.status === 404) {
    return 'Elementul nu mai există. Reîncarcă pagina.'
  }

  if (response.status === 400) {
    const problem = await response.json()

    if (problem.errors?.AllocationStarted) {
      return 'Repartizarea a avut loc, deci liceele nu se mai pot schimba.'
    }

    if (problem.errors?.ChosenByParent) {
      return 'Nu se poate șterge, pentru că un părinte a ales deja o specializare de aici.'
    }

    return 'Verifică datele introduse.'
  }

  return 'Modificarea nu a putut fi salvată. Încearcă din nou.'
}
