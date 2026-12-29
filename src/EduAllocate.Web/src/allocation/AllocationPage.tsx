import { useEffect, useState } from 'react'
import './AllocationPage.css'

type Row = {
  studentId: number
  lastName: string
  firstName: string
  admissionAverage: number
  status: 'Allocated' | 'NotAllocatedNoSeats' | 'NotAllocatedNoPreferences'
  highSchool: string | null
  specialization: string | null
  schoolClass: string | null
}

type Allocation = { runAt: string | null; results: Row[] }

export default function AllocationPage() {
  const [allocation, setAllocation] = useState<Allocation | null>(null)
  const [failed, setFailed] = useState(false)
  const done = Boolean(allocation?.runAt)

  useEffect(() => {
    if (done) return

    async function load() {
      try {
        const response = await fetch('/api/allocation')
        if (!response.ok) throw new Error()
        setAllocation(await response.json())
        setFailed(false)
      } catch {
        setFailed(true)
      }
    }

    load()
    const timer = setInterval(load, 10000)
    return () => clearInterval(timer)
  }, [done])

  return (
    <section className="allocation-page">
      <h2>Repartizare</h2>
      {failed && <p>Rezultatele nu au putut fi încărcate.</p>}
      {allocation && !allocation.runAt && (
        <p>Repartizarea se face automat după închiderea perioadei de opțiuni.</p>
      )}
      {allocation?.runAt && (
        <>
          <p>Realizată la {new Date(allocation.runAt).toLocaleString('ro-RO')}</p>
          <div className="allocation-table">
            <table>
              <thead>
                <tr><th>#</th><th>Elev</th><th>Media</th><th>Liceu</th><th>Specializare</th><th>Clasa</th></tr>
              </thead>
              <tbody>
                {allocation.results.map((row, index) => (
                  <tr key={row.studentId}>
                    <td>{index + 1}</td>
                    <td>{row.lastName} {row.firstName}</td>
                    <td>{row.admissionAverage.toFixed(2)}</td>
                    {row.status === 'Allocated' ? (
                      <>
                        <td>{row.highSchool}</td>
                        <td>{row.specialization}</td>
                        <td>{row.schoolClass}</td>
                      </>
                    ) : (
                      <td colSpan={3}>
                        {row.status === 'NotAllocatedNoSeats'
                          ? 'Nerepartizat: nu mai sunt locuri la opțiunile alese'
                          : 'Nerepartizat: fără opțiuni trimise'}
                      </td>
                    )}
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </>
      )}
    </section>
  )
}
