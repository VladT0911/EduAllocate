import type { Student, StudentFormData } from './student'

export async function getStudents(): Promise<Student[]> {
  const response = await fetch('/api/students')

  if (!response.ok) {
    throw new Error(`Loading students failed: ${response.status}`)
  }

  return response.json()
}

export async function saveStudent(id: number | null, data: StudentFormData): Promise<string | null> {
  const response = await fetch(id === null ? '/api/students' : `/api/students/${id}`, {
    method: id === null ? 'POST' : 'PUT',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(data),
  })

  if (response.ok) {
    return null
  }

  if (response.status === 404) {
    return 'Elevul nu mai există.'
  }

  if (response.status === 400) {
    const problem = await response.json()
    return problem.errors?.CnpAlreadyUsed
      ? 'Există deja un elev cu acest CNP.'
      : 'Verifică datele introduse.'
  }

  return 'Elevul nu a putut fi salvat. Încearcă din nou.'
}

export type GeneratedPassword = {
  username: string
  password: string
}

export async function generatePassword(studentId: number): Promise<GeneratedPassword> {
  const response = await fetch(`/api/students/${studentId}/password`, { method: 'POST' })

  if (!response.ok) {
    throw new Error(`Generating the password failed: ${response.status}`)
  }

  return response.json()
}