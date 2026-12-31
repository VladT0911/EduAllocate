import type { GeneratedPassword } from '../students/studentsApi'

export type MiddleSchool = {
  id: number
  name: string
}

export async function getMiddleSchools(): Promise<MiddleSchool[]> {
  const response = await fetch('/api/middle-schools')

  if (!response.ok) {
    throw new Error(`Loading middle schools failed: ${response.status}`)
  }

  return response.json()
}

export async function addMiddleSchool(name: string): Promise<string | null> {
  const response = await fetch('/api/middle-schools', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ name }),
  })

  return response.ok ? null : readError(response)
}

export async function deleteMiddleSchool(id: number): Promise<string | null> {
  const response = await fetch(`/api/middle-schools/${id}`, { method: 'DELETE' })
  return response.ok ? null : readError(response)
}

export async function generateSchoolPassword(id: number): Promise<GeneratedPassword> {
  const response = await fetch(`/api/middle-schools/${id}/password`, { method: 'POST' })

  if (!response.ok) {
    throw new Error(`Generating the password failed: ${response.status}`)
  }

  return response.json()
}

async function readError(response: Response): Promise<string> {
  if (response.status === 404) {
    return 'Gimnaziul nu mai există. Reîncarcă pagina.'
  }

  if (response.status === 400) {
    const problem = await response.json()
    return problem.errors?.name?.[0] ?? 'Verifică datele introduse.'
  }

  return 'Modificarea nu a putut fi salvată. Încearcă din nou.'
}
