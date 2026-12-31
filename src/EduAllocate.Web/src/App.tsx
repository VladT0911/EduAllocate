import { useEffect, useState } from 'react'
import PreferencePeriodPage from './preference-period/PreferencePeriodPage'
import PreferencesPage from './preferences/PreferencesPage'
import AllocationPage from './allocation/AllocationPage'
import StudentsPage from './students/StudentsPage'
import HighSchoolsPage from './high-schools/HighSchoolsPage'
import MiddleSchoolsPage from './middle-schools/MiddleSchoolsPage'
import LoginPage from './login/LoginPage'
import { getCurrentUser, logout, type CurrentUser } from './login/loginApi'
import HighSchoolSeatsPage from './high-schools/HighSchoolSeatsPage'
import ResultPage from './result/ResultPage'
import GradesPage from './grades/GradesPage'

const pagesByRole = {
  Administrator: [
    { name: 'Licee', Content: HighSchoolsPage },
    { name: 'Gimnazii', Content: MiddleSchoolsPage },
    { name: 'Perioada', Content: PreferencePeriodPage },
    { name: 'Alocare', Content: AllocationPage },
  ],
  MiddleSchoolAdministrator: [
    { name: 'Elevi', Content: StudentsPage },
  ],
  Parent: [
    { name: 'Opțiuni', Content: PreferencesPage },
    { name: 'Licee', Content: HighSchoolSeatsPage },
    { name: 'Note', Content: GradesPage },
    { name: 'Rezultat', Content: ResultPage },
  ],
}

function App() {
  const [user, setUser] = useState<CurrentUser | null>()

  useEffect(() => {
    getCurrentUser().then(setUser).catch(() => setUser(null))
  }, [])

  if (user === undefined) {
    return <p role="status">Se încarcă…</p>
  }

  if (user === null) {
    return <LoginPage onLogin={setUser} />
  }

  return <Workspace user={user} onLogout={() => setUser(null)} />
}

type WorkspaceProps = {
  user: CurrentUser
  onLogout: () => void
}

function Workspace({ user, onLogout }: WorkspaceProps) {
  const pages = pagesByRole[user.role]
  const [currentPage, setCurrentPage] = useState(pages[0])
  const [error, setError] = useState('')

  async function handleLogout() {
    try {
      await logout()
      onLogout()
    } catch {
      setError('Deconectarea nu a reușit. Încearcă din nou.')
    }
  }

  return (
    <>
      <header className="app-header">
        <span>EduAllocate</span>
        <nav aria-label="Meniu principal">
          {pages.map((page) => (
            <button
              key={page.name}
              type="button"
              aria-current={page === currentPage ? 'page' : undefined}
              onClick={() => setCurrentPage(page)}
            >
              {page.name}
            </button>
          ))}
          <button type="button" onClick={handleLogout}>Deconectare</button>
        </nav>
      </header>
      {error && <p className="error-message" role="alert">{error}</p>}
      <currentPage.Content />
    </>
  )
}

export default App
