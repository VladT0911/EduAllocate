using EduAllocate.Shared.Domain;

namespace EduAllocate.Modules.StudentManagement.Domain;

public static class StudentValidation
{
    extension(Student.Unvalidated student)
    {
        public Result<Student.Validated, IReadOnlyList<StudentError>> Validate()
        {
            var identity = Result.Combine(
                Cnp.Create(student.Cnp).ToErrorList(e => (StudentError)new StudentError.InvalidCnp(e)),
                PersonName.Create(student.LastName).ToErrorList(e => (StudentError)new StudentError.InvalidName(e)),
                PersonName.Create(student.FirstName).ToErrorList(e => (StudentError)new StudentError.InvalidName(e)),
                (cnp, last, first) => (cnp, last, first));
            var grades = Result.Combine(
                Optional("RomanianGrade", student.RomanianGrade),
                Optional("MathGrade", student.MathGrade),
                Optional("MiddleSchoolAverage", student.MiddleSchoolAverage),
                (romanian, math, middle) => (romanian, math, middle));
            return Result.Combine(identity, grades, (i, g) =>
                new Student.Validated(i.cnp, i.last, i.first, g.romanian, g.math, g.middle));
        }
    }

    private static Result<Grade?, IReadOnlyList<StudentError>> Optional(string field, decimal? value) =>
        value is null
            ? Result<Grade?, IReadOnlyList<StudentError>>.Success(null)
            : Grade.Create(value.Value)
                .Map(grade => (Grade?)grade)
                .ToErrorList(e => (StudentError)new StudentError.InvalidGrade(field, e));
}
