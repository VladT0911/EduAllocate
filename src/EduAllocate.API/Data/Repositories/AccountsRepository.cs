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
        : new Account(row.Username, PasswordHash.FromDatabase(row.PasswordHash), row.Role, row.StudentId, row.MiddleSchoolId);
  }

  public async Task<string?> SaveParentPasswordAsync(int studentId, int middleSchoolId, PasswordHash passwordHash, CancellationToken ct)
  {
    string? cnp = await db.Students.Where(s => s.Id == studentId && s.MiddleSchoolId == middleSchoolId).Select(s => s.Cnp).FirstOrDefaultAsync(ct);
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

  public async Task<string?> SaveSchoolPasswordAsync(int middleSchoolId, PasswordHash passwordHash, CancellationToken ct)
  {
    if (!await db.MiddleSchools.AnyAsync(s => s.Id == middleSchoolId, ct))
      return null;

    AccountEntity? row = await db.Accounts.FirstOrDefaultAsync(a => a.MiddleSchoolId == middleSchoolId, ct);
    if (row is null)
    {
      row = new AccountEntity
      {
        Username = $"scoala{middleSchoolId}",
        PasswordHash = passwordHash.Value,
        Role = Role.MiddleSchoolAdministrator,
        MiddleSchoolId = middleSchoolId,
      };
      db.Accounts.Add(row);
    }
    else
    {
      row.PasswordHash = passwordHash.Value;
    }

    await db.SaveChangesAsync(ct);
    return row.Username;
  }
}
