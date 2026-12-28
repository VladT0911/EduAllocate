import type { Student } from './student'

type StudentCardProps = {
  student: Student
  onEdit: () => void
}

type GradeProps = {
  label: string
  value: number | null
}

function formatGrade(grade: number | null) {
  if (grade === null) {
    return 'lipsește'
  }

  return grade.toFixed(2).replace('.', ',')
}

function Grade({ label, value }: GradeProps) {
  return (
    <div className={value === null ? 'grade grade-missing' : 'grade'}>
      <dt>{label}</dt>
      <dd>{formatGrade(value)}</dd>
    </div>
  )
}

function StudentCard({ student, onEdit }: StudentCardProps) {
  return (
    <li className="student-card">
      <span className="avatar" aria-hidden="true">
        {student.lastName[0]}{student.firstName[0]}
      </span>

      <div className="student-name">
        <h2>{student.lastName} {student.firstName}</h2>
        <span className={student.isEligible ? 'status status-yes' : 'status status-no'}>
          {student.isEligible ? 'Eligibil' : 'Date incomplete'}
        </span>
      </div>

      <dl className="grades">
        <Grade label="Română" value={student.romanianGrade} />
        <Grade label="Matematică" value={student.mathGrade} />
        <Grade label="Media V-VIII" value={student.middleSchoolAverage} />
        <Grade label="Admitere" value={student.admissionAverage} />
      </dl>

      <button type="button" onClick={onEdit}>Modifică</button>
    </li>
  )
}

export default StudentCard
