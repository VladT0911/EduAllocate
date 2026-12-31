export type Role = 'Administrator' | 'MiddleSchoolAdministrator' | 'Parent'

export type CurrentUser = {
  username: string
  role: Role
}

export async function getCurrentUser(): Promise<CurrentUser | null> {
  const response = await fetch('/api/auth/me')
  return response.ok ? response.json() : null
}

export async function login(username: string, password: string): Promise<CurrentUser | null> {
  const response = await fetch('/api/auth/login', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ username, password }),
  })

  if (response.status === 401) {
    return null
  }

  if (!response.ok) {
    throw new Error(`Login failed: ${response.status}`)
  }

  return response.json()
}

export async function logout(): Promise<void> {
  const response = await fetch('/api/auth/logout', { method: 'POST' })

  if (!response.ok) {
    throw new Error(`Logout failed: ${response.status}`)
  }
}
