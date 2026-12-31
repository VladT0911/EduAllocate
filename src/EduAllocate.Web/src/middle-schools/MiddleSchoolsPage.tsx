import { useEffect, useState } from 'react'
import ConfigurationForm from '../high-schools/ConfigurationForm'
import DeleteDialog from '../high-schools/DeleteDialog'
import PasswordDialog from '../students/PasswordDialog'
import {
  addMiddleSchool,
  deleteMiddleSchool,
  generateSchoolPassword,
  getMiddleSchools,
  type MiddleSchool,
} from './middleSchoolsApi'
import '../students/StudentsPage.css'

function MiddleSchoolsPage() {
  const [middleSchools, setMiddleSchools] = useState<MiddleSchool[] | null>(null)
  const [hasLoadError, setHasLoadError] = useState(false)
  const [isFormOpen, setIsFormOpen] = useState(false)
  const [schoolToDelete, setSchoolToDelete] = useState<MiddleSchool | null>(null)
  const [passwordSchool, setPasswordSchool] = useState<MiddleSchool | null>(null)
  const [error, setError] = useState<string | null>(null)

  function loadMiddleSchools() {
    getMiddleSchools()
      .then((loadedMiddleSchools) => {
        setMiddleSchools(loadedMiddleSchools)
        setHasLoadError(false)
      })
      .catch(() => setHasLoadError(true))
  }

  useEffect(loadMiddleSchools, [])

  function openForm() {
    setError(null)
    setIsFormOpen(true)
  }

  function openDelete(school: MiddleSchool) {
    setError(null)
    setSchoolToDelete(school)
  }

  async function handleAdd(name: string) {
    const addError = await addMiddleSchool(name)
    setError(addError)

    if (addError === null) {
      setIsFormOpen(false)
      loadMiddleSchools()
    }
  }

  async function handleDelete(school: MiddleSchool) {
    const deleteError = await deleteMiddleSchool(school.id)
    setError(deleteError)

    if (deleteError === null) {
      setSchoolToDelete(null)
      loadMiddleSchools()
    }
  }

  return (
    <main className="students-page">
      <div className="page-title">
        <h1>Gimnazii</h1>
        <button type="button" className="primary" onClick={openForm}>Adaugă gimnaziu</button>
      </div>

      {hasLoadError && (
        <p className="error-message" role="alert">Gimnaziile nu au putut fi încărcate. Reîncarcă pagina.</p>
      )}

      {middleSchools?.length === 0 && <p>Nu există încă niciun gimnaziu. Apasă „Adaugă gimnaziu”.</p>}

      <ul className="student-list">
        {middleSchools?.map((school) => (
          <li key={school.id} className="student-card">
            <div className="student-name">
              <h2>{school.name}</h2>
            </div>
            <button type="button" onClick={() => setPasswordSchool(school)}>Generează parola</button>
            <button type="button" onClick={() => openDelete(school)}>Șterge</button>
          </li>
        ))}
      </ul>

      {isFormOpen && (
        <ConfigurationForm
          target={{ title: 'Adaugă un gimnaziu', url: '/api/middle-schools', method: 'POST', name: '' }}
          error={error}
          onSave={(data) => handleAdd(data.name)}
          onCancel={() => setIsFormOpen(false)}
        />
      )}

      {schoolToDelete && (
        <DeleteDialog
          target={{
            title: 'Ștergi gimnaziul?',
            message: `„${schoolToDelete.name}” se șterge împreună cu elevii lui, conturile părinților și opțiunile lor.`,
            url: `/api/middle-schools/${schoolToDelete.id}`,
          }}
          error={error}
          onConfirm={() => handleDelete(schoolToDelete)}
          onCancel={() => setSchoolToDelete(null)}
        />
      )}

      {passwordSchool && (
        <PasswordDialog
          title="Parola gimnaziului"
          message={`Se generează o parolă nouă pentru administratorul de la „${passwordSchool.name}”.`}
          onGenerate={() => generateSchoolPassword(passwordSchool.id)}
          onClose={() => setPasswordSchool(null)}
        />
      )}
    </main>
  )
}

export default MiddleSchoolsPage
