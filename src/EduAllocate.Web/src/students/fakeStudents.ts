import type { Student, StudentFormData } from './student'

export const fakeStudents: Student[] = [
  {
    id: 1,
    cnp: '0000000000001',
    lastName: 'Popescu',
    firstName: 'Ana',
    romanianGrade: 9.15,
    mathGrade: 9.2,
    middleSchoolAverage: 9.75,
    admissionAverage: 9.17,
    isEligible: true,
  },
  {
    id: 2,
    cnp: '0000000000002',
    lastName: 'Ionescu',
    firstName: 'Andrei',
    romanianGrade: 8,
    mathGrade: null,
    middleSchoolAverage: 8.5,
    admissionAverage: null,
    isEligible: false,
  },
]

export function buildFakeStudent(id: number, data: StudentFormData): Student {
  let admissionAverage: number | null = null

  if (data.romanianGrade !== null && data.mathGrade !== null) {
    const hundredths = Math.round(data.romanianGrade * 100) + Math.round(data.mathGrade * 100)
    admissionAverage = Math.floor(hundredths / 2) / 100
  }

  return {
    ...data,
    id,
    admissionAverage,
    isEligible: admissionAverage !== null && data.middleSchoolAverage !== null,
  }
}
