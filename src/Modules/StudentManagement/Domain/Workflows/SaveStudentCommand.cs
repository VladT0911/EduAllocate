namespace EduAllocate.Modules.StudentManagement.Domain.Workflows;

public sealed record SaveStudentCommand(int? StudentId, Student.Unvalidated Student);
