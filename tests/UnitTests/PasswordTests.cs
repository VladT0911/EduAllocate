using EduAllocate.Modules.IdentityAccess.Domain;

namespace UnitTests;

public class PasswordTests
{
  [Fact]
  public void Generate_ReturnsEightAllowedCharacters()
  {
    string password = PasswordGenerator.Generate();

    Assert.Equal(8, password.Length);
    Assert.All(password, character => Assert.Contains(character, PasswordGenerator.Characters));
  }

  [Fact]
  public void Matches_CorrectPassword_ReturnsTrue()
  {
    PasswordHash hash = PasswordHash.Create("Kp7mXw3R");

    Assert.True(PasswordHash.FromDatabase(hash.Value).Matches("Kp7mXw3R"));
  }

  [Theory]
  [InlineData("kp7mXw3R")]
  [InlineData("Kp7mXw3")]
  [InlineData("")]
  public void Matches_WrongPassword_ReturnsFalse(string password)
  {
    PasswordHash hash = PasswordHash.Create("Kp7mXw3R");

    Assert.False(hash.Matches(password));
  }

  [Fact]
  public void Create_SamePassword_GivesDifferentHashes()
  {
    Assert.NotEqual(PasswordHash.Create("Kp7mXw3R"), PasswordHash.Create("Kp7mXw3R"));
  }
}
