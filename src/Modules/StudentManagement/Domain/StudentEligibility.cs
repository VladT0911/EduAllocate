namespace EduAllocate.Modules.StudentManagement.Domain;

public static class StudentEligibility
{
    extension(Student.Validated s)
    {
        public Student CheckEligibility() =>
            s is { RomanianGrade: { } romanian, MathGrade: { } math, MiddleSchoolAverage: { } middle }
                ? new Student.Eligible(s.Cnp, s.LastName, s.FirstName, romanian, math, middle)
                : new Student.Incomplete(s.Cnp, s.LastName, s.FirstName, s.RomanianGrade, s.MathGrade, s.MiddleSchoolAverage);
    }
}
