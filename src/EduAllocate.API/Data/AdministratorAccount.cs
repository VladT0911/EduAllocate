using EduAllocate.Modules.IdentityAccess.Domain;
using EduAllocate.Modules.IdentityAccess.Infrastructure.Entities;

namespace EduAllocate.API.Data;

public static class AdministratorAccount
{
  public static void Create(EduAllocateContext db, IConfiguration configuration)
  {
    if (db.Accounts.Any(a => a.Role == Role.Administrator))
      return;

    string password = configuration["AdministratorPassword"]
        ?? throw new InvalidOperationException("Missing AdministratorPassword in the application settings.");

    db.Accounts.Add(new AccountEntity
    {
      Username = "admin",
      PasswordHash = PasswordHash.Create(password).Value,
      Role = Role.Administrator,
    });
    db.SaveChanges();
  }
}
