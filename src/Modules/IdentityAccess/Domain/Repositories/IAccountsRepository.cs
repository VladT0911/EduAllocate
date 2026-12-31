namespace EduAllocate.Modules.IdentityAccess.Domain.Repositories;

public interface IAccountsRepository
{
  Task<Account?> FindAsync(string username, CancellationToken ct);
  /// <summary>Returns null when the student does not belong to the school.</summary>
  Task<string?> SaveParentPasswordAsync(int studentId, int middleSchoolId, PasswordHash passwordHash, CancellationToken ct);
  /// <summary>Returns null when the school does not exist.</summary>
  Task<string?> SaveSchoolPasswordAsync(int middleSchoolId, PasswordHash passwordHash, CancellationToken ct);
}
