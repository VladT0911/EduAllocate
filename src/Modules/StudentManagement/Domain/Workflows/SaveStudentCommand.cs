namespace EduAllocate.Modules.StudentManagement.Domain.Workflows;

public sealed record SaveStudentCommand(int? StudentId, int MiddleSchoolId, Student.Unvalidated Student);
