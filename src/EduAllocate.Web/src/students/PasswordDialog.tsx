import { useEffect, useRef, useState } from 'react'
import type { GeneratedPassword } from './studentsApi'

type PasswordDialogProps = {
  title: string
  message: string
  onGenerate: () => Promise<GeneratedPassword>
  onClose: () => void
}

function PasswordDialog({ title, message, onGenerate, onClose }: PasswordDialogProps) {
  const dialogRef = useRef<HTMLDialogElement>(null)
  const [generated, setGenerated] = useState<GeneratedPassword | null>(null)
  const [hasError, setHasError] = useState(false)
  const [busy, setBusy] = useState(false)

  useEffect(() => {
    const dialog = dialogRef.current
    dialog?.showModal()

    return () => dialog?.close()
  }, [])

  async function handleGenerate() {
    setBusy(true)
    setHasError(false)

    try {
      setGenerated(await onGenerate())
    } catch {
      setHasError(true)
    }

    setBusy(false)
  }

  return (
    <dialog ref={dialogRef} className="student-form" onCancel={onClose}>
      <h2>{title}</h2>

      {generated ? (
        <>
          <p>Notează datele acum. Parola nu va mai fi afișată.</p>
          <dl className="generated-password">
            <dt>Utilizator</dt>
            <dd>{generated.username}</dd>
            <dt>Parola</dt>
            <dd>{generated.password}</dd>
          </dl>
          <div className="student-form-buttons">
            <button type="button" className="primary" onClick={onClose}>Am notat</button>
          </div>
        </>
      ) : (
        <>
          <p>{message} Dacă are deja una, cea veche nu va mai funcționa.</p>
          {hasError && (
            <p className="error-message" role="alert">Parola nu a putut fi generată. Încearcă din nou.</p>
          )}
          <div className="student-form-buttons">
            <button type="button" onClick={onClose}>Renunță</button>
            <button type="button" className="primary" disabled={busy} onClick={handleGenerate}>
              Generează parola
            </button>
          </div>
        </>
      )}
    </dialog>
  )
}

export default PasswordDialog
