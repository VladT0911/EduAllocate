using EduAllocate.Modules.IdentityAccess.Domain.Repositories;

namespace EduAllocate.Modules.IdentityAccess.Domain.Workflows;

public sealed class GenerateSchoolPasswordWorkflow(IAccountsRepository repository)
{
  public async Task<GeneratedPassword?> ExecuteAsync(int middleSchoolId, CancellationToken ct)
  {
    string password = PasswordGenerator.Generate();
    string? username = await repository.SaveSchoolPasswordAsync(middleSchoolId, PasswordHash.Create(password), ct);
    return username is null ? null : new GeneratedPassword(username, password);
  }
}
