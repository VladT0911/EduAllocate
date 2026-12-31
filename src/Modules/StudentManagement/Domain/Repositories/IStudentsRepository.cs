namespace EduAllocate.Modules.StudentManagement.Domain.Repositories;

public interface IStudentsRepository
{
  Task<bool> CnpExistsAsync(Cnp cnp, int? exceptStudentId, CancellationToken ct);
  Task<int> AddAsync(int middleSchoolId, Student student, CancellationToken ct);
  Task<bool> UpdateAsync(int studentId, int middleSchoolId, Student student, CancellationToken ct);
}
