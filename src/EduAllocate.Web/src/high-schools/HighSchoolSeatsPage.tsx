import { useEffect, useState } from 'react'
import { formatCount, type HighSchool } from './highSchool'
import { getHighSchools } from './highSchoolsApi'
import './HighSchoolsPage.css'

function HighSchoolSeatsPage() {
  const [highSchools, setHighSchools] = useState<HighSchool[] | null>(null)
  const [hasLoadError, setHasLoadError] = useState(false)

  useEffect(() => {
    getHighSchools()
      .then(setHighSchools)
      .catch(() => setHasLoadError(true))
  }, [])

  return (
    <main className="high-schools-page">
      <div className="page-title">
        <h1>Licee și locuri</h1>
      </div>

      {hasLoadError && (
        <p className="error-message" role="alert">Liceele nu au putut fi încărcate. Reîncarcă pagina.</p>
      )}

      {highSchools?.length === 0 && <p>Nu există încă niciun liceu.</p>}

      <ul className="high-school-list">
        {highSchools?.map((highSchool) => (
          <li key={highSchool.id} className="high-school">
            <h2>{highSchool.name}</h2>

            {highSchool.specializations.length === 0 && <p>Nu are încă specializări.</p>}

            {highSchool.specializations.map((specialization) => (
              <div key={specialization.id} className="specialization specialization-title">
                <h3>{specialization.name}</h3>
                <span className="seats">{formatCount(specialization.availableSeats, 'loc', 'locuri')}</span>
              </div>
            ))}
          </li>
        ))}
      </ul>
    </main>
  )
}

export default HighSchoolSeatsPage