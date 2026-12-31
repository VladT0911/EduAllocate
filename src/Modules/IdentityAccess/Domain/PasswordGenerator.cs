using System.Security.Cryptography;

namespace EduAllocate.Modules.IdentityAccess.Domain;

public static class PasswordGenerator
{
  public const int Length = 8;
  public const string Characters = "ABCDEFGHJKMNPQRSTUVWXYZabcdefghjkmnpqrstuvwxyz23456789";

  public static string Generate() => RandomNumberGenerator.GetString(Characters, Length);
}
