namespace EduAllocate.Modules.IdentityAccess.Domain.Repositories;

public interface IAccountsRepository
{
  Task<Account?> FindAsync(string username, CancellationToken ct);
  Task<string?> SaveParentPasswordAsync(int studentId, PasswordHash passwordHash, CancellationToken ct);
}
