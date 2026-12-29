using EduAllocate.Modules.StudentManagement.Domain;

namespace EduAllocate.API.Endpoints;

public sealed record InputStudent(
    string? Cnp, string? LastName, string? FirstName,
    decimal? RomanianGrade, decimal? MathGrade, decimal? MiddleSchoolAverage)
{
  public Student.Unvalidated ToUnvalidated() =>
      new(Cnp, LastName, FirstName, RomanianGrade, MathGrade, MiddleSchoolAverage);
}
