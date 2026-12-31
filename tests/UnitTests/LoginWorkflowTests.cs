using EduAllocate.Modules.IdentityAccess.Domain;
using EduAllocate.Modules.IdentityAccess.Domain.Repositories;
using EduAllocate.Modules.IdentityAccess.Domain.Workflows;

namespace UnitTests;

public class LoginWorkflowTests
{
  [Fact]
  public async Task ExecuteAsync_CorrectPassword_ReturnsAccount()
  {
    Account? account = await LoginAsync("admin", "Kp7mXw3R");

    Assert.Equal(Role.Administrator, account?.Role);
  }

  [Theory]
  [InlineData("admin", "wrong")]
  [InlineData("unknown", "Kp7mXw3R")]
  [InlineData("", "")]
  [InlineData(null, null)]
  public async Task ExecuteAsync_WrongData_ReturnsNull(string? username, string? password)
  {
    Assert.Null(await LoginAsync(username, password));
  }

  private static Task<Account?> LoginAsync(string? username, string? password) =>
      new LoginWorkflow(new FakeAccountsRepository())
          .ExecuteAsync(username, password, TestContext.Current.CancellationToken);

  private sealed class FakeAccountsRepository : IAccountsRepository
  {
    private readonly Account _admin = new("admin", PasswordHash.Create("Kp7mXw3R"), Role.Administrator, null);

    public Task<Account?> FindAsync(string username, CancellationToken ct) =>
        Task.FromResult(username == _admin.Username ? _admin : null);

    public Task<string?> SaveParentPasswordAsync(int studentId, int middleSchoolId, PasswordHash passwordHash, CancellationToken ct) =>
        throw new NotSupportedException();

    public Task<string?> SaveSchoolPasswordAsync(int middleSchoolId, PasswordHash passwordHash, CancellationToken ct) =>
        throw new NotSupportedException();
  }
}
