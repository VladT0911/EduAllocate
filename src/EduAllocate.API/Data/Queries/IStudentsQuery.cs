namespace EduAllocate.API.Data.Queries;

public interface IStudentsQuery
{
  Task<IReadOnlyList<StudentRow>> GetAllAsync(int? middleSchoolId, CancellationToken ct);
}

public sealed record StudentRow(
    int Id, string Cnp, string LastName, string FirstName,
    decimal? RomanianGrade, decimal? MathGrade, decimal? MiddleSchoolAverage,
    decimal? AdmissionAverage, bool IsEligible);
