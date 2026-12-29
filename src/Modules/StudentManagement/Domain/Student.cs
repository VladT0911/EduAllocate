using System.Diagnostics;

namespace EduAllocate.Modules.StudentManagement.Domain;

public abstract record Student
{
    private Student() { }

    public sealed record Unvalidated(
        string? Cnp, string? LastName, string? FirstName,
        decimal? RomanianGrade, decimal? MathGrade, decimal? MiddleSchoolAverage) : Student;

    public sealed record Validated(
        Cnp Cnp, PersonName LastName, PersonName FirstName,
        Grade? RomanianGrade, Grade? MathGrade, Grade? MiddleSchoolAverage) : Student;

    public sealed record Incomplete(
        Cnp Cnp, PersonName LastName, PersonName FirstName,
        Grade? RomanianGrade, Grade? MathGrade, Grade? MiddleSchoolAverage) : Student
    {
        /// <summary>Exists when both exam grades exist, even without the middle school average.</summary>
        public Grade? AdmissionAverage =>
            RomanianGrade is not null && MathGrade is not null ? Grade.Average(RomanianGrade, MathGrade) : null;
    }

    public sealed record Eligible(
        Cnp Cnp, PersonName LastName, PersonName FirstName,
        Grade RomanianGrade, Grade MathGrade, Grade MiddleSchoolAverage) : Student
    {
        public Grade AdmissionAverage => Grade.Average(RomanianGrade, MathGrade);
    }

    public TResult Match<TResult>(
        Func<Unvalidated, TResult> unvalidated,
        Func<Validated, TResult> validated,
        Func<Incomplete, TResult> incomplete,
        Func<Eligible, TResult> eligible) => this switch
        {
            Unvalidated s => unvalidated(s),
            Validated s => validated(s),
            Incomplete s => incomplete(s),
            Eligible s => eligible(s),
            _ => throw new UnreachableException(),
        };
}
