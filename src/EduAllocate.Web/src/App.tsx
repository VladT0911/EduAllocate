import { useState } from 'react'
import PreferencePeriodPage from './preference-period/PreferencePeriodPage'
import PreferencesPage from './preferences/PreferencesPage'
import AllocationPage from './allocation/AllocationPage'
import StudentsPage from './students/StudentsPage'
import HighSchoolsPage from './high-schools/HighSchoolsPage'

const pages = [
  { name: 'Elevi', Content: StudentsPage },
  { name: 'Licee', Content: HighSchoolsPage },
  { name: 'Perioada', Content: PreferencePeriodPage },
  { name: 'Opțiuni', Content: PreferencesPage },
  { name: 'Alocare', Content: AllocationPage },
]

function App() {
  const [currentPage, setCurrentPage] = useState(pages[0])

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
        </nav>
      </header>
      <currentPage.Content />
    </>
  )
}

export default App
