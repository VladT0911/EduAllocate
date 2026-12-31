using EduAllocate.Modules.IdentityAccess.Domain;
using EduAllocate.Modules.IdentityAccess.Domain.Repositories;
using EduAllocate.Modules.IdentityAccess.Domain.Workflows;

namespace UnitTests;

public class GenerateParentPasswordWorkflowTests
{
  private readonly FakeAccountsRepository _repository = new();

  [Fact]
  public async Task ExecuteAsync_KnownStudent_SavesHashOfReturnedPassword()
  {
    GeneratedPassword? generated = await GenerateAsync(1);

    Assert.Equal("5000000000011", generated?.Username);
    Assert.True(_repository.SavedHash?.Matches(generated!.Password));
  }

  [Fact]
  public async Task ExecuteAsync_UnknownStudent_ReturnsNull()
  {
    Assert.Null(await GenerateAsync(99));
  }

  [Fact]
  public async Task ExecuteAsync_Administrator_GeneratesSchoolPassword()
  {
    GeneratedPassword? generated = await new GenerateSchoolPasswordWorkflow(_repository)
        .ExecuteAsync(1, TestContext.Current.CancellationToken);

    Assert.Equal("scoala1", generated?.Username);
    Assert.True(_repository.SavedHash?.Matches(generated!.Password));
  }

  private Task<GeneratedPassword?> GenerateAsync(int studentId) =>
      new GenerateParentPasswordWorkflow(_repository).ExecuteAsync(studentId, 1, TestContext.Current.CancellationToken);

  private sealed class FakeAccountsRepository : IAccountsRepository
  {
    public PasswordHash? SavedHash { get; private set; }

    public Task<Account?> FindAsync(string username, CancellationToken ct) => throw new NotSupportedException();

    public Task<string?> SaveParentPasswordAsync(int studentId, int middleSchoolId, PasswordHash passwordHash, CancellationToken ct)
    {
      if (studentId != 1)
        return Task.FromResult<string?>(null);

      SavedHash = passwordHash;
      return Task.FromResult<string?>("5000000000011");
    }

    public Task<string?> SaveSchoolPasswordAsync(int middleSchoolId, PasswordHash passwordHash, CancellationToken ct)
    {
      SavedHash = passwordHash;
      return Task.FromResult<string?>($"scoala{middleSchoolId}");
    }
  }
}
