import { useEffect, useState } from 'react'
import type { ConfigurationFormData, DeleteTarget, FormTarget, HighSchool } from './highSchool'
import { deleteConfiguration, getHighSchools, saveConfiguration } from './highSchoolsApi'
import ConfigurationForm from './ConfigurationForm'
import DeleteDialog from './DeleteDialog'
import HighSchoolCard from './HighSchoolCard'
import './HighSchoolsPage.css'

function HighSchoolsPage() {
  const [highSchools, setHighSchools] = useState<HighSchool[] | null>(null)
  const [hasLoadError, setHasLoadError] = useState(false)
  const [formTarget, setFormTarget] = useState<FormTarget | null>(null)
  const [formError, setFormError] = useState<string | null>(null)
  const [deleteTarget, setDeleteTarget] = useState<DeleteTarget | null>(null)
  const [deleteError, setDeleteError] = useState<string | null>(null)

  function loadHighSchools() {
    getHighSchools()
      .then((loadedHighSchools) => {
        setHighSchools(loadedHighSchools)
        setHasLoadError(false)
      })
      .catch(() => setHasLoadError(true))
  }

  useEffect(loadHighSchools, [])

  function openForm(target: FormTarget) {
    setFormTarget(target)
    setFormError(null)
  }

  async function handleSave(target: FormTarget, data: ConfigurationFormData) {
    const error = await saveConfiguration(target, data)
    setFormError(error)

    if (error === null) {
      setFormTarget(null)
      loadHighSchools()
    }
  }

  function openDelete(target: DeleteTarget) {
    setDeleteTarget(target)
    setDeleteError(null)
  }

  async function handleDelete(target: DeleteTarget) {
    const error = await deleteConfiguration(target.url)
    setDeleteError(error)

    if (error === null) {
      setDeleteTarget(null)
      loadHighSchools()
    }
  }

  return (
    <main className="high-schools-page">
      <div className="page-title">
        <h1>Licee</h1>
        <button
          type="button"
          className="primary"
          onClick={() => openForm({ title: 'Adaugă un liceu', url: '/api/high-schools', method: 'POST', name: '' })}
        >
          Adaugă liceu
        </button>
      </div>

      {hasLoadError && (
        <p className="error-message" role="alert">Liceele nu au putut fi încărcate. Reîncarcă pagina.</p>
      )}

      {highSchools?.length === 0 && <p>Nu există încă niciun liceu. Apasă „Adaugă liceu”.</p>}

      <ul className="high-school-list">
        {highSchools?.map((highSchool) => (
          <HighSchoolCard
            key={highSchool.id}
            highSchool={highSchool}
            onOpenForm={openForm}
            onDelete={openDelete}
          />
        ))}
      </ul>

      {formTarget && (
        <ConfigurationForm
          target={formTarget}
          error={formError}
          onSave={(data) => handleSave(formTarget, data)}
          onCancel={() => setFormTarget(null)}
        />
      )}

      {deleteTarget && (
        <DeleteDialog
          target={deleteTarget}
          error={deleteError}
          onConfirm={() => handleDelete(deleteTarget)}
          onCancel={() => setDeleteTarget(null)}
        />
      )}
    </main>
  )
}

export default HighSchoolsPage
