using EduAllocate.Modules.StudentManagement.Domain;
using EduAllocate.Modules.StudentManagement.Domain.Repositories;
using EduAllocate.Modules.StudentManagement.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using EduAllocate.Modules.IdentityAccess.Infrastructure.Entities;

namespace EduAllocate.API.Data.Repositories;

public sealed class StudentsRepository(EduAllocateContext db) : IStudentsRepository
{
  public Task<bool> CnpExistsAsync(Cnp cnp, int? exceptStudentId, CancellationToken ct) =>
      db.Students.AnyAsync(s => s.Cnp == cnp.Value && s.Id != exceptStudentId, ct);

  public async Task<int> AddAsync(int middleSchoolId, Student student, CancellationToken ct)
  {
    StudentEntity row = ToEntity(0, student);
    row.MiddleSchoolId = middleSchoolId;
    db.Students.Add(row);
    await db.SaveChangesAsync(ct);
    return row.Id;
  }

  public async Task<bool> UpdateAsync(int studentId, int middleSchoolId, Student student, CancellationToken ct)
  {
    if (!await db.Students.AnyAsync(s => s.Id == studentId && s.MiddleSchoolId == middleSchoolId, ct))
      return false;

    StudentEntity row = ToEntity(studentId, student);
    row.MiddleSchoolId = middleSchoolId;
    db.Students.Update(row);

    AccountEntity? account = await db.Accounts.FirstOrDefaultAsync(a => a.StudentId == studentId, ct);
    if (account is not null)
      account.Username = row.Cnp;
    await db.SaveChangesAsync(ct);
    return true;
  }

  private static StudentEntity ToEntity(int id, Student student) => student switch
  {
    Student.Incomplete s => new StudentEntity
    {
      Id = id,
      Cnp = s.Cnp.Value,
      LastName = s.LastName.Value,
      FirstName = s.FirstName.Value,
      RomanianGrade = s.RomanianGrade?.Value,
      MathGrade = s.MathGrade?.Value,
      MiddleSchoolAverage = s.MiddleSchoolAverage?.Value,
      AdmissionAverage = s.AdmissionAverage?.Value,
    },
    Student.Eligible s => new StudentEntity
    {
      Id = id,
      Cnp = s.Cnp.Value,
      LastName = s.LastName.Value,
      FirstName = s.FirstName.Value,
      RomanianGrade = s.RomanianGrade.Value,
      MathGrade = s.MathGrade.Value,
      MiddleSchoolAverage = s.MiddleSchoolAverage.Value,
      AdmissionAverage = s.AdmissionAverage.Value,
    },
    _ => throw new InvalidOperationException("Only a student with checked eligibility can be saved."),
  };
}
