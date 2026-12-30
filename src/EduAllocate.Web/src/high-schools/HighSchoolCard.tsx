import { formatCount, type DeleteTarget, type FormTarget, type HighSchool } from './highSchool'

type HighSchoolCardProps = {
  highSchool: HighSchool
  onOpenForm: (target: FormTarget) => void
  onDelete: (target: DeleteTarget) => void
}

function HighSchoolCard({ highSchool, onOpenForm, onDelete }: HighSchoolCardProps) {
  const highSchoolUrl = `/api/high-schools/${highSchool.id}`
  const totalSeats = highSchool.specializations.reduce(
    (total, specialization) => total + specialization.availableSeats, 0)

  return (
    <li className="high-school">
      <details>
        <summary>
          <div className="high-school-name">
            <h2>{highSchool.name}</h2>
            <p>
              {formatCount(highSchool.specializations.length, 'specializare', 'specializări')}
              {', '}
              {formatCount(totalSeats, 'loc', 'locuri')}
            </p>
          </div>
          <button
            type="button"
            onClick={() => onOpenForm({
              title: 'Modifică liceul', url: highSchoolUrl, method: 'PUT', name: highSchool.name,
            })}
          >
            Modifică
          </button>
          <button
            type="button"
            onClick={() => onDelete({
              title: 'Ștergi liceul?',
              message: `„${highSchool.name}” se șterge împreună cu specializările și clasele lui.`,
              url: highSchoolUrl,
            })}
          >
            Șterge
          </button>
        </summary>

        {highSchool.specializations.map((specialization) => {
          const specializationUrl = `${highSchoolUrl}/specializations/${specialization.id}`
          const classesUrl = `/api/specializations/${specialization.id}/classes`

          return (
            <section key={specialization.id} className="specialization">
              <div className="specialization-title">
                <h3>{specialization.name}</h3>
                <span className="seats">{formatCount(specialization.availableSeats, 'loc', 'locuri')}</span>
                <button
                  type="button"
                  onClick={() => onOpenForm({
                    title: 'Modifică specializarea',
                    url: specializationUrl,
                    method: 'PUT',
                    name: specialization.name,
                  })}
                >
                  Modifică
                </button>
                <button
                  type="button"
                  onClick={() => onDelete({
                    title: 'Ștergi specializarea?',
                    message: `„${specialization.name}” se șterge împreună cu clasele ei.`,
                    url: specializationUrl,
                  })}
                >
                  Șterge
                </button>
              </div>

              <ul className="school-classes">
                {specialization.schoolClasses.map((schoolClass) => (
                  <li key={schoolClass.id} className="school-class">
                    <button
                      type="button"
                      title="Modifică clasa"
                      onClick={() => onOpenForm({
                        title: 'Modifică clasa',
                        url: `${classesUrl}/${schoolClass.id}`,
                        method: 'PUT',
                        name: schoolClass.name,
                        capacity: schoolClass.capacity,
                      })}
                    >
                      Clasa {schoolClass.name}
                      <span>{formatCount(schoolClass.capacity, 'loc', 'locuri')}</span>
                      ✎
                    </button>
                    <button
                      type="button"
                      title="Șterge clasa"
                      aria-label={`Șterge clasa ${schoolClass.name}`}
                      onClick={() => onDelete({
                        title: 'Ștergi clasa?',
                        message: `Clasa ${schoolClass.name} de la „${specialization.name}” se șterge.`,
                        url: `${classesUrl}/${schoolClass.id}`,
                      })}
                    >
                      ✕
                    </button>
                  </li>
                ))}
                <li>
                  <button
                    type="button"
                    className="add"
                    onClick={() => onOpenForm({
                      title: 'Adaugă o clasă', url: classesUrl, method: 'POST', name: '', capacity: null,
                    })}
                  >
                    + Clasă
                  </button>
                </li>
              </ul>
            </section>
          )
        })}

        <button
          type="button"
          className="add"
          onClick={() => onOpenForm({
            title: 'Adaugă o specializare', url: `${highSchoolUrl}/specializations`, method: 'POST', name: '',
          })}
        >
          + Specializare
        </button>
      </details>
    </li>
  )
}

export default HighSchoolCard
