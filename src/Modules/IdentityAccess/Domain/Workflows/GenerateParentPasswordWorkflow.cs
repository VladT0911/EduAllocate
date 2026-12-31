using EduAllocate.Modules.IdentityAccess.Domain.Repositories;

namespace EduAllocate.Modules.IdentityAccess.Domain.Workflows;

public sealed record GeneratedPassword(string Username, string Password);

public sealed class GenerateParentPasswordWorkflow(IAccountsRepository repository)
{
  public async Task<GeneratedPassword?> ExecuteAsync(int studentId, int middleSchoolId, CancellationToken ct)
  {
    string password = PasswordGenerator.Generate();
    string? username = await repository.SaveParentPasswordAsync(studentId, middleSchoolId, PasswordHash.Create(password), ct);
    return username is null ? null : new GeneratedPassword(username, password);
  }
}
