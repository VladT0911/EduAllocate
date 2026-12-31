using EduAllocate.Modules.IdentityAccess.Domain.Repositories;

namespace EduAllocate.Modules.IdentityAccess.Domain.Workflows;

public sealed class LoginWorkflow(IAccountsRepository repository)
{
  public async Task<Account?> ExecuteAsync(string? username, string? password, CancellationToken ct)
  {
    if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
      return null;

    Account? account = await repository.FindAsync(username.Trim(), ct);
    return account is not null && account.PasswordHash.Matches(password) ? account : null;
  }
}
