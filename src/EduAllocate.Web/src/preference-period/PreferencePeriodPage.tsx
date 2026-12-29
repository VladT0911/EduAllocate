import { useEffect, useState, type FormEvent } from "react";
import DateTimeField from "./DateTimeField";
import "./PreferencePeriodPage.css";

interface PreferencePeriod {
  opensAt: string; // "2027-01-10T08:00:00", ora locală
  closesAt: string;
}

// Adaptează la ruta din backend
const URL = "/api/preference-period";

// în formular păstrăm "YYYY-MM-DDTHH:mm"
const toInput = (value: string) => {
  const d = new Date(value);
  d.setMinutes(d.getMinutes() - d.getTimezoneOffset());
  return d.toISOString().slice(0, 16);
};
export default function PreferencePeriodPage() {
  const [form, setForm] = useState<PreferencePeriod>({ opensAt: "", closesAt: "" });
  const [loading, setLoading] = useState(true);
  const [loadFailed, setLoadFailed] = useState(false);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");
  const [saved, setSaved] = useState(false);

  useEffect(() => {
    const controller = new AbortController();

    async function load() {
      try {
        const res = await fetch(URL, { signal: controller.signal });
        // 404 = perioada nu a fost încă stabilită
        if (res.status !== 404) {
          if (!res.ok) throw new Error();
          const data: PreferencePeriod = await res.json();
          setForm({ opensAt: toInput(data.opensAt), closesAt: toInput(data.closesAt) });
        }
      } catch {
        if (controller.signal.aborted) return;
        setLoadFailed(true);
        setError("Perioada nu a putut fi încărcată. Reîncarcă pagina.");
      }
      setLoading(false);
    }

    load();
    return () => controller.abort();
  }, []);

  // ambele valori au același format, deci se pot compara ca text
  const invalidOrder =
    form.opensAt !== "" && form.closesAt !== "" && form.closesAt <= form.opensAt;

  const change = (field: keyof PreferencePeriod, value: string) => {
    setForm((current) => ({ ...current, [field]: value }));
    setSaved(false);
    setError("");
  };

  async function submit(event: FormEvent) {
    event.preventDefault();
    if (invalidOrder || !form.opensAt || !form.closesAt) return;

    setSaving(true);
    setError("");
    try {
      const res = await fetch(URL, {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(form),
      });
      if (res.ok) {
        setSaved(true);
      } else {
        // backend-ul poate trimite ProblemDetails sau { message }
        const body = await res.json().catch(() => null);
 setError(body?.errors?.period?.[0] ?? body?.detail ?? 'Perioada nu a putut fi salvată.')     }
    } catch {
      setError("Serverul nu răspunde. Încearcă din nou.");
    } finally {
      setSaving(false);
    }
  }

  return (
    <main className="period-page">
      <h1>Perioada de opțiuni</h1>

      {loading ? (
        <p>Se încarcă…</p>
      ) : (
        <form className="period-card" onSubmit={submit}>
          <DateTimeField
            label="Data de deschidere"
            value={form.opensAt}
            {...form}
            defaultTime="08:00"
            onChange={(value) => change("opensAt", value)}
          />
          <DateTimeField
            label="Termen-limită"
            value={form.closesAt}
            {...form}
            defaultTime="23:59"
            onChange={(value) => change("closesAt", value)}
          />

          {invalidOrder && (
            <p className="period-error" role="alert">
              Termenul-limită trebuie să fie după data de deschidere.
            </p>
          )}
          {error && <p className="period-error" role="alert">{error}</p>}
          {saved && <p className="period-success" role="status">Perioada a fost salvată.</p>}

          <button type="submit" disabled={saving || invalidOrder || loadFailed || !form.opensAt || !form.closesAt}>
            {saving ? "Se salvează…" : "Salvează perioada"}
          </button>
        </form>
      )}
    </main>
  );
}