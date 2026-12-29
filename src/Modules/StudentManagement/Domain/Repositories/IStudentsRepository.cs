namespace EduAllocate.Modules.StudentManagement.Domain.Repositories;

public interface IStudentsRepository
{
  Task<bool> CnpExistsAsync(Cnp cnp, int? exceptStudentId, CancellationToken ct);
  Task<int> AddAsync(Student student, CancellationToken ct);
  Task<bool> UpdateAsync(int studentId, Student student, CancellationToken ct);
}
