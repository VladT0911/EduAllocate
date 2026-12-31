using Microsoft.EntityFrameworkCore;

namespace EduAllocate.API.Data.Queries;

internal sealed class StudentsQuery(EduAllocateContext db) : IStudentsQuery
{
  public async Task<IReadOnlyList<StudentRow>> GetAllAsync(int? middleSchoolId, CancellationToken ct) =>
      await db.Students
          .AsNoTracking()
          .Where(s => middleSchoolId == null || s.MiddleSchoolId == middleSchoolId)
          .OrderBy(s => s.LastName).ThenBy(s => s.FirstName).ThenBy(s => s.Id)
          .Select(s => new StudentRow(
              s.Id, s.Cnp, s.LastName, s.FirstName,
              s.RomanianGrade, s.MathGrade, s.MiddleSchoolAverage, s.AdmissionAverage,
              s.RomanianGrade != null && s.MathGrade != null && s.MiddleSchoolAverage != null))
          .ToListAsync(ct);
}
