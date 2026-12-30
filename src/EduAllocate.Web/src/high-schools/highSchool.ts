export type SchoolClass = {
  id: number
  name: string
  capacity: number
}

export type Specialization = {
  id: number
  name: string
  availableSeats: number
  schoolClasses: SchoolClass[]
}

export type HighSchool = {
  id: number
  name: string
  specializations: Specialization[]
}

export function formatCount(count: number, one: string, many: string): string {
  if (count === 1) {
    return `1 ${one}`
  }

  const lastTwoDigits = count % 100
  const needsDe = count >= 20 && (lastTwoDigits === 0 || lastTwoDigits >= 20)
  return needsDe ? `${count} de ${many}` : `${count} ${many}`
}


export type FormTarget = {
  title: string
  url: string
  method: 'POST' | 'PUT'
  name: string
  capacity?: number | null
}

export type ConfigurationFormData = {
  name: string
  capacity?: number
}


export type DeleteTarget = {
  title: string
  message: string
  url: string
}
