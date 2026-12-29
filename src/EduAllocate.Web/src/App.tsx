import PreferencePeriodPage from './preference-period/PreferencePeriodPage'
import StudentsPage from './students/StudentsPage'
import PreferencesPage from './preferences/PreferencesPage'
import AllocationPage from './allocation/AllocationPage'

function App() {
  return (
    <>
      <header className="app-header">EduAllocate</header>
      <PreferencePeriodPage />
      <StudentsPage />
      <PreferencesPage />
      <AllocationPage />
    </>
  )
}

export default App
