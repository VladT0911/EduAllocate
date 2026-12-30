import { useEffect, useRef } from 'react'
import type { ConfigurationFormData, FormTarget } from './highSchool'

type ConfigurationFormProps = {
  target: FormTarget
  error: string | null
  onSave: (data: ConfigurationFormData) => void
  onCancel: () => void
}

function ConfigurationForm({ target, error, onSave, onCancel }: ConfigurationFormProps) {
  const dialogRef = useRef<HTMLDialogElement>(null)
  const hasCapacity = target.capacity !== undefined

  useEffect(() => {
    const dialog = dialogRef.current
    dialog?.showModal()

    return () => dialog?.close()
  }, [])

  function handleSubmit(event: React.SubmitEvent<HTMLFormElement>) {
    event.preventDefault()
    const formData = new FormData(event.currentTarget)
    const name = String(formData.get('name')).trim()

    onSave(hasCapacity ? { name, capacity: Number(formData.get('capacity')) } : { name })
  }

  return (
    <dialog ref={dialogRef} className="student-form" onCancel={onCancel}>
      <h2>{target.title}</h2>

      <form onSubmit={handleSubmit}>
        <label>
          Nume
          <input name="name" defaultValue={target.name} required maxLength={100} />
        </label>
        {hasCapacity && (
          <label>
            Număr de locuri
            <input
              name="capacity"
              defaultValue={target.capacity ?? ''}
              required
              inputMode="numeric"
              pattern="[1-9][0-9]{0,2}"
              title="Un număr între 1 și 999"
            />
          </label>
        )}
        {error && <p className="error-message" role="alert">{error}</p>}
        <div className="student-form-buttons">
          <button type="button" onClick={onCancel}>Renunță</button>
          <button type="submit" className="primary">Salvează</button>
        </div>
      </form>
    </dialog>
  )
}

export default ConfigurationForm
