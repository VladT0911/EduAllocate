using System.Security.Cryptography;

namespace EduAllocate.Modules.IdentityAccess.Domain;

public sealed record PasswordHash
{
  private const int SaltSize = 16;
  private const int HashSize = 32;
  private const int Iterations = 210_000;

  public string Value { get; }

  private PasswordHash(string value) => Value = value;

  public static PasswordHash Create(string password)
  {
    byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
    byte[] hash = Compute(password, salt);
    return new PasswordHash($"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}");
  }

  public static PasswordHash FromDatabase(string value) => new(value);

  public bool Matches(string password)
  {
    string[] parts = Value.Split('.');
    byte[] salt = Convert.FromBase64String(parts[0]);
    byte[] expected = Convert.FromBase64String(parts[1]);
    return CryptographicOperations.FixedTimeEquals(Compute(password, salt), expected);
  }

  private static byte[] Compute(string password, byte[] salt) =>
      Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA512, HashSize);
}
