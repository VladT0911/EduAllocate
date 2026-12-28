import { useState } from 'react'
import { buildFakeStudent, fakeStudents } from './fakeStudents'
import type { Student, StudentFormData } from './student'
import StudentCard from './StudentCard'
import StudentForm from './StudentForm'
import './StudentsPage.css'

function StudentsPage() {
  const [students, setStudents] = useState(fakeStudents)
  const [isFormOpen, setIsFormOpen] = useState(false)
  const [editedStudent, setEditedStudent] = useState<Student | null>(null)

  function openForm(student: Student | null) {
    setEditedStudent(student)
    setIsFormOpen(true)
  }

  function handleSave(data: StudentFormData) {
    if (editedStudent) {
      const updatedStudent = buildFakeStudent(editedStudent.id, data)
      setStudents(students.map((student) =>
        student.id === updatedStudent.id ? updatedStudent : student))
    } else {
      setStudents([...students, buildFakeStudent(students.length + 1, data)])
    }

    setIsFormOpen(false)
  }

  return (
    <main className="students-page">
      <div className="page-title">
        <h1>Elevi și note</h1>
        <button type="button" className="primary" onClick={() => openForm(null)}>Adaugă elev</button>
      </div>

      <ul className="student-list">
        {students.map((student) => (
          <StudentCard key={student.id} student={student} onEdit={() => openForm(student)} />
        ))}
      </ul>

      {isFormOpen && (
        <StudentForm
          student={editedStudent}
          onSave={handleSave}
          onCancel={() => setIsFormOpen(false)}
        />
      )}
    </main>
  )
}

export default StudentsPage
