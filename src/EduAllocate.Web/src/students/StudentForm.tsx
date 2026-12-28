import { useEffect, useRef } from 'react'
import type { Student, StudentFormData } from './student'

type StudentFormProps = {
  student: Student | null
  onSave: (data: StudentFormData) => void
  onCancel: () => void
}

function readText(formData: FormData, name: string) {
  return String(formData.get(name)).trim()
}

function readGrade(formData: FormData, name: string) {
  const text = readText(formData, name)
  return text === '' ? null : Number(text)
}

function StudentForm({ student, onSave, onCancel }: StudentFormProps) {
  const dialogRef = useRef<HTMLDialogElement>(null)

  useEffect(() => {
    const dialog = dialogRef.current
    dialog?.showModal()

    return () => dialog?.close()
  }, [])

  function handleSubmit(event: React.SubmitEvent<HTMLFormElement>) {
    event.preventDefault()
    const formData = new FormData(event.currentTarget)

    onSave({
      cnp: readText(formData, 'cnp'),
      lastName: readText(formData, 'lastName'),
      firstName: readText(formData, 'firstName'),
      romanianGrade: readGrade(formData, 'romanianGrade'),
      mathGrade: readGrade(formData, 'mathGrade'),
      middleSchoolAverage: readGrade(formData, 'middleSchoolAverage'),
    })
  }

  return (
    <dialog ref={dialogRef} className="student-form" onCancel={onCancel}>
      <h2>{student ? 'Modifică elevul' : 'Adaugă elev'}</h2>

      <form onSubmit={handleSubmit}>
        <label>
          CNP
          <input name="cnp" defaultValue={student?.cnp} required pattern="[0-9]{13}" title="CNP-ul are 13 cifre" />
        </label>
        <label>
          Nume
          <input name="lastName" defaultValue={student?.lastName} required />
        </label>
        <label>
          Prenume
          <input name="firstName" defaultValue={student?.firstName} required />
        </label>
        <label>
          Nota la română
          <input name="romanianGrade" type="number" min="1" max="10" step="0.01" defaultValue={student?.romanianGrade ?? ''} />
        </label>
        <label>
          Nota la matematică
          <input name="mathGrade" type="number" min="1" max="10" step="0.01" defaultValue={student?.mathGrade ?? ''} />
        </label>
        <label>
          Media claselor V-VIII
          <input name="middleSchoolAverage" type="number" min="1" max="10" step="0.01" defaultValue={student?.middleSchoolAverage ?? ''} />
        </label>

        <div className="student-form-buttons">
          <button type="button" onClick={onCancel}>Renunță</button>
          <button type="submit" className="primary">Salvează</button>
        </div>
      </form>
    </dialog>
  )
}

export default StudentForm
