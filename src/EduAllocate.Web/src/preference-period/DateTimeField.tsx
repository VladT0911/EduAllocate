import { useState } from "react";
import { DayPicker } from "react-day-picker";
import { ro } from "react-day-picker/locale";
import "react-day-picker/style.css";

interface Props {
  label: string;
  value: string; // "YYYY-MM-DDTHH:mm" sau ""
  opensAt: string;
  closesAt: string;
  defaultTime: string;
  onChange: (value: string) => void;
}

const pad = (n: number) => String(n).padStart(2, "0");
// nu folosim toISOString(): ar muta data în UTC
const toDay = (d: Date) => `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}`;
const parse = (value: string) => (value ? new Date(value) : undefined);

export default function DateTimeField(props: Props) {
  const { label, value, opensAt, closesAt, defaultTime, onChange } = props;
  const [open, setOpen] = useState(false);

  const start = opensAt.slice(0, 10);
  const end = closesAt.slice(0, 10);
  const selected = parse(value);
  const time = value.slice(11, 16) || defaultTime;

  return (
    <div className="date-field">
      <span>{label}</span>
      <button type="button" className="date-trigger" aria-expanded={open} onClick={() => setOpen(!open)}>
        {selected
          ? selected.toLocaleString("ro-RO", { dateStyle: "long", timeStyle: "short" })
          : "Alege data"}
      </button>

      {open && (
        <div className="date-popup">
          <DayPicker
            locale={ro}
            defaultMonth={selected}
            modifiers={{
              period: (d) => start !== "" && toDay(d) >= start && (end === "" ? toDay(d) === start : toDay(d) < end),
              deadline: (d) => toDay(d) === end,
            }}
            modifiersClassNames={{ period: "day-period", deadline: "day-deadline" }}
            onDayClick={(day) => onChange(`${toDay(day)}T${time}`)}
          />
          <label className="date-time">
            Ora
            <input
              type="time"
              value={time}
              disabled={!value}
              onChange={(e) => e.target.value && onChange(`${value.slice(0, 10)}T${e.target.value}`)}
            />
          </label>
          <button type="button" className="date-trigger" onClick={() => setOpen(false)}>
            Gata
          </button>
        </div>
      )}
    </div>
  );
}