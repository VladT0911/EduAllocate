import { useEffect, useRef } from 'react'
import type { DeleteTarget } from './highSchool'

type DeleteDialogProps = {
  target: DeleteTarget
  error: string | null
  onConfirm: () => void
  onCancel: () => void
}

function DeleteDialog({ target, error, onConfirm, onCancel }: DeleteDialogProps) {
  const dialogRef = useRef<HTMLDialogElement>(null)

  useEffect(() => {
    const dialog = dialogRef.current
    dialog?.showModal()

    return () => dialog?.close()
  }, [])

  return (
    <dialog ref={dialogRef} className="student-form" onCancel={onCancel}>
      <h2>{target.title}</h2>
      <p>{target.message}</p>
      {error && <p className="error-message" role="alert">{error}</p>}
      <div className="student-form-buttons">
        <button type="button" onClick={onCancel}>Renunță</button>
        {error === null && (
          <button type="button" className="danger" onClick={onConfirm}>Șterge</button>
        )}
      </div>
    </dialog>
  )
}

export default DeleteDialog
