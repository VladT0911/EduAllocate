using System.Diagnostics;

namespace EduAllocate.Modules.StudentManagement.Domain.Workflows;

public abstract record SaveStudentError
{
  private SaveStudentError() { }

  public sealed record InvalidStudent(IReadOnlyList<StudentError> Errors) : SaveStudentError;
  public sealed record CnpAlreadyUsed(Cnp Cnp) : SaveStudentError;
  public sealed record StudentNotFound(int StudentId) : SaveStudentError;

  public IReadOnlyList<string> ToMessages() => this switch
  {
    InvalidStudent e => [.. e.Errors.Select(error => error.ToMessage())],
    CnpAlreadyUsed e => [$"CNP already used: '{e.Cnp}'."],
    StudentNotFound e => [$"Student not found: {e.StudentId}."],
    _ => throw new UnreachableException(),
  };
}
