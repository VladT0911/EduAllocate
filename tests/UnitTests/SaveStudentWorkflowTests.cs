using EduAllocate.Modules.StudentManagement.Domain;
using EduAllocate.Modules.StudentManagement.Domain.Repositories;
using EduAllocate.Modules.StudentManagement.Domain.Workflows;

namespace UnitTests;

public class SaveStudentWorkflowTests
{
  private const string AnaCnp = "5000000000011";
  private const string MihaiCnp = "5000000000012";

  private readonly FakeStudentsRepository _repository = new();

  [Fact]
  public async Task ExecuteAsync_NewStudent_IsSaved()
  {
    SaveStudentError? error = await SaveAsync(null, AnaCnp, 9.15m);

    Assert.Null(error);
    Assert.IsType<Student.Eligible>(_repository.Students[1]);
  }

  [Fact]
  public async Task ExecuteAsync_CnpOfAnotherStudent_Fails()
  {
    await SaveAsync(null, AnaCnp, 9m);

    SaveStudentError? error = await SaveAsync(null, AnaCnp, 8m);

    Assert.IsType<SaveStudentError.CnpAlreadyUsed>(error);
    Assert.Single(_repository.Students);
  }

  [Fact]
  public async Task ExecuteAsync_ExistingStudentWithSameCnp_IsUpdated()
  {
    await SaveAsync(null, AnaCnp, 9m);

    SaveStudentError? error = await SaveAsync(1, AnaCnp, null);

    Assert.Null(error);
    Assert.IsType<Student.Incomplete>(_repository.Students[1]);
  }

  [Fact]
  public async Task ExecuteAsync_UnknownStudent_Fails()
  {
    SaveStudentError? error = await SaveAsync(99, MihaiCnp, 8m);

    Assert.IsType<SaveStudentError.StudentNotFound>(error);
  }

  [Fact]
  public async Task ExecuteAsync_InvalidData_ReportsAllErrorsAndSavesNothing()
  {
    SaveStudentError? error = await SaveAsync(null, "1", 11m);

    var invalid = Assert.IsType<SaveStudentError.InvalidStudent>(error);
    Assert.Equal(2, invalid.Errors.Count);
    Assert.Empty(_repository.Students);
  }

  private async Task<SaveStudentError?> SaveAsync(int? studentId, string cnp, decimal? romanian)
  {
    var student = new Student.Unvalidated(cnp, "Popescu", "Ana", romanian, 9.20m, 9.75m);
    var workflow = new SaveStudentWorkflow(_repository);
    var result = await workflow.ExecuteAsync(
        new SaveStudentCommand(studentId, 1, student), TestContext.Current.CancellationToken);
    return result.Match(_ => (SaveStudentError?)null, error => error);
  }

  private sealed class FakeStudentsRepository : IStudentsRepository
  {
    public Dictionary<int, Student> Students { get; } = [];

    public Task<bool> CnpExistsAsync(Cnp cnp, int? exceptStudentId, CancellationToken ct) =>
        Task.FromResult(Students.Any(s => s.Key != exceptStudentId && CnpOf(s.Value) == cnp));

    public Task<int> AddAsync(int middleSchoolId, Student student, CancellationToken ct)
    {
      int id = Students.Count + 1;
      Students[id] = student;
      return Task.FromResult(id);
    }

    public Task<bool> UpdateAsync(int studentId, int middleSchoolId, Student student, CancellationToken ct)
    {
      if (!Students.ContainsKey(studentId))
        return Task.FromResult(false);

      Students[studentId] = student;
      return Task.FromResult(true);
    }

    private static Cnp? CnpOf(Student student) => student switch
    {
      Student.Incomplete s => s.Cnp,
      Student.Eligible s => s.Cnp,
      _ => null,
    };
  }
}
