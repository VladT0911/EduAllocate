import { useEffect, useState } from 'react'
import './ResultPage.css'

type MyResult = {
  runAt: string | null
  status: 'Allocated' | 'NotAllocatedNoSeats' | 'NotAllocatedNoPreferences' | 'NotEligible' | null
  highSchool: string | null
  specialization: string | null
  schoolClass: string | null
  reason: string | null
}

export default function ResultPage() {
  const [result, setResult] = useState<MyResult | null>(null)
  const [failed, setFailed] = useState(false)
  const done = Boolean(result?.runAt)

  useEffect(() => {
    if (done) return

    async function load() {
      try {
        const response = await fetch('/api/allocation/mine')
        if (!response.ok) throw new Error()
        setResult(await response.json())
        setFailed(false)
      } catch {
        setFailed(true)
      }
    }

    // Până la repartizare întrebăm din nou, ca rezultatul să apară singur.
    load()
    const timer = setInterval(load, 10000)
    return () => clearInterval(timer)
  }, [done])

  return (
    <main className="result-page">
      <h1>Rezultatul repartizării</h1>

      {failed && (
        <p className="error-message" role="alert">Rezultatul nu a putut fi încărcat. Se încearcă din nou.</p>
      )}
      {!result && !failed && <p role="status">Se încarcă…</p>}

      {result && !result.runAt && (
        <section className="result-card">
          <p>Rezultatul nu este disponibil încă.</p>
          <p>Repartizarea se face automat după închiderea perioadei de opțiuni.</p>
        </section>
      )}

      {result?.runAt && (
        <section className="result-card">
          {result.status === 'Allocated' ? (
            <>
              <h2>Elevul a fost repartizat</h2>
              <dl>
                <dt>Liceu</dt>
                <dd>{result.highSchool}</dd>
                <dt>Specializare</dt>
                <dd>{result.specialization}</dd>
                <dt>Clasa</dt>
                <dd>{result.schoolClass}</dd>
              </dl>
            </>
          ) : (
            <>
              <h2>Elevul nu a fost repartizat</h2>
              <p>{result.reason}</p>
            </>
          )}
          <p className="result-date">Repartizare din {new Date(result.runAt).toLocaleString('ro-RO')}</p>
        </section>
      )}
    </main>
  )
}
