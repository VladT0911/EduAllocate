import { useEffect, useState } from 'react'
import type { Student } from '../students/student'
import './GradesPage.css'

// O valoare lipsă nu este 0, deci o spunem explicit.
function formatGrade(grade: number | null) {
  return grade === null ? 'lipsește' : grade.toFixed(2).replace('.', ',')
}

export default function GradesPage() {
  const [student, setStudent] = useState<Student | null>(null)
  const [failed, setFailed] = useState(false)

  useEffect(() => {
    async function load() {
      try {
        const response = await fetch('/api/students/mine')
        if (!response.ok) throw new Error()
        setStudent(await response.json())
      } catch {
        setFailed(true)
      }
    }

    load()
  }, [])

  const rows: [string, number | null][] = student
    ? [
        ['Română', student.romanianGrade],
        ['Matematică', student.mathGrade],
        ['Media claselor V-VIII', student.middleSchoolAverage],
        ['Media de admitere', student.admissionAverage],
      ]
    : []

  return (
    <main className="grades-page">
      <h1>Note și medie</h1>

      {failed && <p className="error-message" role="alert">Datele nu au putut fi încărcate. Reîncarcă pagina.</p>}
      {!student && !failed && <p role="status">Se încarcă…</p>}

      {student && (
        <section className="grades-card">
          <h2>{student.lastName} {student.firstName}</h2>
          <dl>
            {rows.map(([label, value]) => (
              <div key={label} className={value === null ? 'missing' : undefined}>
                <dt>{label}</dt>
                <dd>{formatGrade(value)}</dd>
              </div>
            ))}
          </dl>
        </section>
      )}
    </main>
  )
}
