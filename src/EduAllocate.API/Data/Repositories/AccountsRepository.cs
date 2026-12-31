using EduAllocate.Modules.IdentityAccess.Domain;
using EduAllocate.Modules.IdentityAccess.Domain.Repositories;
using EduAllocate.Modules.IdentityAccess.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace EduAllocate.API.Data.Repositories;

public sealed class AccountsRepository(EduAllocateContext db) : IAccountsRepository
{
  public async Task<Account?> FindAsync(string username, CancellationToken ct)
  {
    AccountEntity? row = await db.Accounts.AsNoTracking().FirstOrDefaultAsync(a => a.Username == username, ct);
    return row is null
        ? null
        : new Account(row.Username, PasswordHash.FromDatabase(row.PasswordHash), row.Role, row.StudentId);
  }

  public async Task<string?> SaveParentPasswordAsync(int studentId, PasswordHash passwordHash, CancellationToken ct)
  {
    string? cnp = await db.Students.Where(s => s.Id == studentId).Select(s => s.Cnp).FirstOrDefaultAsync(ct);
    if (cnp is null)
      return null;

    AccountEntity? row = await db.Accounts.FirstOrDefaultAsync(a => a.StudentId == studentId, ct);
    if (row is null)
    {
      db.Accounts.Add(new AccountEntity
      {
        Username = cnp,
        PasswordHash = passwordHash.Value,
        Role = Role.Parent,
        StudentId = studentId,
      });
    }
    else
    {
      row.PasswordHash = passwordHash.Value;
    }

    await db.SaveChangesAsync(ct);
    return cnp;
  }
}
