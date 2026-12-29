using EduAllocate.Modules.StudentManagement.Domain.Repositories;
using EduAllocate.Shared.Domain;

namespace EduAllocate.Modules.StudentManagement.Domain.Workflows;

public sealed class SaveStudentWorkflow(IStudentsRepository repository)
{
  public Task<Result<StudentSavedEvent, SaveStudentError>> ExecuteAsync(SaveStudentCommand command, CancellationToken ct) =>
      command.Student.Validate().Match(
          student => SaveAsync(command.StudentId, student, ct),
          errors => Task.FromResult(Failed(new SaveStudentError.InvalidStudent(errors))));

  private async Task<Result<StudentSavedEvent, SaveStudentError>> SaveAsync(
      int? studentId, Student.Validated validated, CancellationToken ct)
  {
    if (await repository.CnpExistsAsync(validated.Cnp, studentId, ct))
      return Failed(new SaveStudentError.CnpAlreadyUsed(validated.Cnp));

    Student student = validated.CheckEligibility();

    if (studentId is null)
      return Saved(await repository.AddAsync(student, ct));

    return await repository.UpdateAsync(studentId.Value, student, ct)
        ? Saved(studentId.Value)
        : Failed(new SaveStudentError.StudentNotFound(studentId.Value));
  }

  private static Result<StudentSavedEvent, SaveStudentError> Saved(int studentId) =>
      Result<StudentSavedEvent, SaveStudentError>.Success(new StudentSavedEvent(studentId));

  private static Result<StudentSavedEvent, SaveStudentError> Failed(SaveStudentError error) =>
      Result<StudentSavedEvent, SaveStudentError>.Failure(error);
}
