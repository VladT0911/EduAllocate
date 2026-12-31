import { useEffect, useState } from 'react'
import type { Student, StudentFormData } from './student'
import { generatePassword, getStudents, saveStudent } from './studentsApi'
import StudentCard from './StudentCard'
import StudentForm from './StudentForm'
import PasswordDialog from './PasswordDialog'
import './StudentsPage.css'

function StudentsPage() {
  const [students, setStudents] = useState<Student[] | null>(null)
  const [hasLoadError, setHasLoadError] = useState(false)
  const [isFormOpen, setIsFormOpen] = useState(false)
  const [editedStudent, setEditedStudent] = useState<Student | null>(null)
  const [formError, setFormError] = useState<string | null>(null)
  const [passwordStudent, setPasswordStudent] = useState<Student | null>(null)

  function loadStudents() {
    getStudents()
      .then((loadedStudents) => {
        setStudents(loadedStudents)
        setHasLoadError(false)
      })
      .catch(() => setHasLoadError(true))
  }

  useEffect(loadStudents, [])

  function openForm(student: Student | null) {
    setEditedStudent(student)
    setFormError(null)
    setIsFormOpen(true)
  }

  async function handleSave(data: StudentFormData) {
    const error = await saveStudent(editedStudent?.id ?? null, data)
    setFormError(error)

    if (error === null) {
      setIsFormOpen(false)
      loadStudents()
    }
  }

  return (
    <main className="students-page">
      <div className="page-title">
        <h1>Elevi și note</h1>
        <button type="button" className="primary" onClick={() => openForm(null)}>Adaugă elev</button>
      </div>

      {hasLoadError && (
        <p className="error-message" role="alert">Elevii nu au putut fi încărcați. Reîncarcă pagina.</p>
      )}

      {students?.length === 0 && <p>Nu există încă niciun elev. Apasă „Adaugă elev”.</p>}

      <ul className="student-list">
        {students?.map((student) => (
          <StudentCard
            key={student.id}
            student={student}
            onEdit={() => openForm(student)}
            onGeneratePassword={() => setPasswordStudent(student)}
          />
        ))}
      </ul>

      {isFormOpen && (
        <StudentForm
          student={editedStudent}
          error={formError}
          onSave={handleSave}
          onCancel={() => setIsFormOpen(false)}
        />
      )}

      {passwordStudent && (
        <PasswordDialog
          title="Parola părintelui"
          message={`Se generează o parolă nouă pentru părintele elevului ${passwordStudent.lastName} ${passwordStudent.firstName}.`}
          onGenerate={() => generatePassword(passwordStudent.id)}
          onClose={() => setPasswordStudent(null)}
        />
      )}
    </main>
  )
}

export default StudentsPage
