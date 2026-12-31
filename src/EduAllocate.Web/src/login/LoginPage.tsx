import { useState, type FormEvent } from 'react'
import { login, type CurrentUser } from './loginApi'
import './LoginPage.css'

type Props = {
  onLogin: (user: CurrentUser) => void
}

function LoginPage({ onLogin }: Props) {
  const [username, setUsername] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)

  async function handleSubmit(event: FormEvent) {
    event.preventDefault()
    setBusy(true)
    setError('')

    try {
      const user = await login(username, password)

      if (user) {
        onLogin(user)
        return
      }

      setError('Utilizator sau parolă greșită.')
      setPassword('')
    } catch {
      setError('Serverul nu răspunde. Încearcă din nou.')
    }

    setBusy(false)
  }

  return (
    <main className="login-page">
      <form className="login-form" onSubmit={handleSubmit}>
        <img src="/favicon.svg" alt="" width="64" height="64" />
        <h1>EduAllocate</h1>
        <p>Părinții se conectează cu CNP-ul elevului și parola primită de la școală.</p>

        <label>
          Utilizator
          <input
            autoComplete="username"
            required
            value={username}
            onChange={(event) => setUsername(event.target.value)}
          />
        </label>

        <label>
          Parola
          <input
            type="password"
            autoComplete="current-password"
            required
            value={password}
            onChange={(event) => setPassword(event.target.value)}
          />
        </label>

        {error && <p className="error-message" role="alert">{error}</p>}

        <button type="submit" className="primary" disabled={busy}>
          Conectează-te
        </button>
      </form>
    </main>
  )
}

export default LoginPage
