export type StudentFormData = {
  cnp: string
  lastName: string
  firstName: string
  romanianGrade: number | null
  mathGrade: number | null
  middleSchoolAverage: number | null
}

export type Student = StudentFormData & {
  id: number
  admissionAverage: number | null
  isEligible: boolean
}
