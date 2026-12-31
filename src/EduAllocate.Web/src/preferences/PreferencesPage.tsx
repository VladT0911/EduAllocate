import { useEffect, useState } from 'react'
import type { Student } from '../students/student'
import './PreferencesPage.css'

type HighSchool = { id: number; name: string; specializations: { id: number; name: string }[] }
type Option = { id: number; label: string }

async function getJson<T>(url: string): Promise<T> {
  const response = await fetch(url)
  if (!response.ok) throw new Error()
  return response.json()
}

export default function PreferencesPage() {
  const [student, setStudent] = useState<Student | null>(null)
  const [options, setOptions] = useState<Option[]>([])
  const [error, setError] = useState('')

  useEffect(() => {
    Promise.all([getJson<Student>('/api/students/mine'), getJson<HighSchool[]>('/api/high-schools')])
      .then(([myStudent, highSchools]) => {
        setStudent(myStudent)
        setOptions(highSchools.flatMap((h) =>
          h.specializations.map((s) => ({ id: s.id, label: `${h.name}: ${s.name}` }))))
      })
      .catch(() => setError('Datele nu au putut fi încărcate.'))
  }, [])

  return (
    <main className="preferences-page">
      <h1>Opțiuni de admitere</h1>
      {error && <p className="preferences-error" role="alert">{error}</p>}

      {!student && !error && <p role="status">Se încarcă…</p>}
      {student && <h2>{student.lastName} {student.firstName}</h2>}

      {student && <PreferenceList student={student} options={options} />}
    </main>
  )
}

function PreferenceList({ student, options }: { student: Student; options: Option[] }) {
  const [ids, setIds] = useState<number[]>([])
  const [version, setVersion] = useState(0)
  const [submitted, setSubmitted] = useState(false)
  const [loaded, setLoaded] = useState(false)
  const [confirming, setConfirming] = useState(false)
  const [busy, setBusy] = useState(false)
  const [message, setMessage] = useState('')
  const [error, setError] = useState('')

  const url = `/api/preferences/${student.id}`
  const isEligible = student.romanianGrade !== null && student.mathGrade !== null && student.middleSchoolAverage !== null
  useEffect(() => {
    getJson<{ specializationIds: number[]; version: number; isSubmitted: boolean }>(url)
      .then((list) => {
        setIds(list.specializationIds)
        setVersion(list.version)
        setSubmitted(list.isSubmitted)
        setLoaded(true)
      })
      .catch(() => setError('Lista nu a putut fi încărcată.'))
  }, [url])

  function change(next: number[]) {
    setIds(next)
    setMessage('')
    setError('')
    setConfirming(false)
  }

  function move(index: number, step: number) {
    const next = [...ids]
    ;[next[index], next[index + step]] = [next[index + step], next[index]]
    change(next)
  }

  async function save(submit: boolean) {
    setBusy(true)
    setMessage('')
    setError('')
    try {
      const response = await fetch(url, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ specializationIds: ids, expectedVersion: version, submit }),
      })
      const body = await response.json().catch(() => null)
      if (response.ok) {
        setVersion(body.version)
        setSubmitted(body.isSubmitted)
        setMessage(submit ? 'Lista a fost transmisă.' : 'Lista a fost salvată.')
      } else {
        setError(body?.errors?.preferences?.[0] ?? `Lista nu a putut fi salvată (cod ${response.status}).`)
      }
    } catch {
      setError('Serverul nu răspunde. Încearcă din nou.')
    } finally {
      setBusy(false)
      setConfirming(false)
    }
  }

  if (!loaded) return <p role="status">{error || 'Se încarcă…'}</p>

  const label = (id: number) => options.find((o) => o.id === id)?.label ?? `Specializarea ${id}`

  return (
    <section className="preferences-card">
      {!isEligible && (
        <p className="preferences-error">
          Datele elevului sunt incomplete. Lista poate fi salvată, dar nu transmisă.
        </p>
      )}
      {submitted && <p>Lista a fost transmisă și nu mai poate fi modificată.</p>}

      {!submitted && (
        <label className="preferences-row">
          Adaugă o specializare
          <select value="" disabled={busy} onChange={(e) => change([...ids, Number(e.target.value)])}>
            <option value="">Alege liceul și specializarea</option>
            {options.filter((o) => !ids.includes(o.id)).map((o) => (
              <option key={o.id} value={o.id}>{o.label}</option>
            ))}
          </select>
        </label>
      )}

      {ids.length === 0 && <p>Nicio opțiune adăugată.</p>}
      <ol>
        {ids.map((id, index) => (
          <li key={id}>
            <span>{index + 1}. {label(id)}</span>
            {!submitted && (
              <div>
                <button aria-label="Mută mai sus" disabled={busy || index === 0} onClick={() => move(index, -1)}>↑</button>
                <button aria-label="Mută mai jos" disabled={busy || index === ids.length - 1} onClick={() => move(index, 1)}>↓</button>
                <button disabled={busy} onClick={() => change(ids.filter((x) => x !== id))}>Șterge</button>
              </div>
            )}
          </li>
        ))}
      </ol>

      {error && <p className="preferences-error" role="alert">{error}</p>}
      {message && <p className="preferences-message" role="status">{message}</p>}

      {!submitted && (
        <div className="preferences-actions">
          {confirming ? (
            <>
              <span>După transmitere lista nu mai poate fi modificată.</span>
              <button disabled={busy} onClick={() => setConfirming(false)}>Renunță</button>
              <button className="primary" disabled={busy} onClick={() => save(true)}>Confirmă transmiterea</button>
            </>
          ) : (
            <>
              <button disabled={busy} onClick={() => save(false)}>Salvează</button>
              <button className="primary" disabled={busy || !isEligible || ids.length === 0} onClick={() => setConfirming(true)}>
                Transmite
              </button>
            </>
          )}
        </div>
      )}
    </section>
  )
}