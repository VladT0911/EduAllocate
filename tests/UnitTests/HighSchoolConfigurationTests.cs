using EduAllocate.Modules.AdmissionConfiguration.Domain;
using EduAllocate.Modules.AdmissionConfiguration.Domain.Repositories;
using EduAllocate.Modules.AdmissionConfiguration.Domain.Workflows;
using EduAllocate.Shared.Domain;

namespace UnitTests;

public class HighSchoolConfigurationTests
{
  private readonly FakeHighSchoolsRepository _repository = new();
  private readonly HighSchoolWorkflow _highSchools;
  private readonly SpecializationWorkflow _specializations;
  private readonly SchoolClassWorkflow _schoolClasses;

  public HighSchoolConfigurationTests()
  {
    _highSchools = new HighSchoolWorkflow(_repository);
    _specializations = new SpecializationWorkflow(_repository);
    _schoolClasses = new SchoolClassWorkflow(_repository);
  }

  private static CancellationToken Ct => TestContext.Current.CancellationToken;

  [Fact]
  public async Task AnyChange_AfterAllocation_Fails()
  {
    _repository.AllocationStarted = true;

    Result<int, ConfigurationError>[] results =
    [
        await _highSchools.SaveAsync(null, "Colegiul Nou", Ct),
            await _highSchools.DeleteAsync(1, Ct),
            await _specializations.SaveAsync(1, null, "Filologie", Ct),
            await _specializations.DeleteAsync(1, 1, Ct),
            await _schoolClasses.SaveAsync(1, null, new SchoolClass.Unvalidated("A", 28), Ct),
            await _schoolClasses.DeleteAsync(1, 1, Ct),
        ];

    Assert.All(results, result => Assert.IsType<ConfigurationError.AllocationStarted>(ErrorOf(result)));
    Assert.Equal(0, _repository.Changes);
  }

  [Fact]
  public async Task DeleteHighSchool_ChosenByParent_Fails()
  {
    _repository.Chosen = true;

    var result = await _highSchools.DeleteAsync(1, Ct);

    Assert.IsType<ConfigurationError.ChosenByParent>(ErrorOf(result));
    Assert.Equal(0, _repository.Changes);
  }

  [Fact]
  public async Task DeleteSpecialization_ChosenByParent_Fails()
  {
    _repository.Chosen = true;

    var result = await _specializations.DeleteAsync(1, 1, Ct);

    Assert.IsType<ConfigurationError.ChosenByParent>(ErrorOf(result));
    Assert.Equal(0, _repository.Changes);
  }

  [Fact]
  public async Task AddSpecialization_UnknownHighSchool_Fails()
  {
    _repository.ParentExists = false;

    var result = await _specializations.SaveAsync(99, null, "Filologie", Ct);

    Assert.IsType<ConfigurationError.NotFound>(ErrorOf(result));
    Assert.Equal(0, _repository.Changes);
  }

  [Fact]
  public async Task AddSchoolClass_ValidData_IsSaved()
  {
    var result = await _schoolClasses.SaveAsync(1, null, new SchoolClass.Unvalidated("A", 28), Ct);

    Assert.Null(ErrorOf(result));
    Assert.Equal(1, _repository.Changes);
  }

  [Fact]
  public async Task AddSchoolClass_InvalidData_ReportsAllErrors()
  {
    var result = await _schoolClasses.SaveAsync(1, null, new SchoolClass.Unvalidated("", 0), Ct);

    var invalid = Assert.IsType<ConfigurationError.InvalidData>(ErrorOf(result));
    Assert.Equal(2, invalid.Messages.Count);
    Assert.Equal(0, _repository.Changes);
  }

  private static ConfigurationError? ErrorOf(Result<int, ConfigurationError> result) =>
      result.Match(_ => (ConfigurationError?)null, error => error);

  private sealed class FakeHighSchoolsRepository : IHighSchoolsRepository
  {
    public bool AllocationStarted { get; set; }
    public bool Chosen { get; set; }
    public bool ParentExists { get; set; } = true;
    public int Changes { get; private set; }

    public Task<bool> IsAllocationStartedAsync(CancellationToken ct) => Task.FromResult(AllocationStarted);

    public Task<int> AddHighSchoolAsync(HighSchool highSchool, CancellationToken ct) => Add();
    public Task<bool> UpdateHighSchoolAsync(int id, HighSchool highSchool, CancellationToken ct) => Change();
    public Task<bool> IsHighSchoolChosenAsync(int id, CancellationToken ct) => Task.FromResult(Chosen);
    public Task<bool> DeleteHighSchoolAsync(int id, CancellationToken ct) => Change();

    public Task<bool> HighSchoolExistsAsync(int id, CancellationToken ct) => Task.FromResult(ParentExists);
    public Task<int> AddSpecializationAsync(int highSchoolId, InstitutionName name, CancellationToken ct) => Add();
    public Task<bool> UpdateSpecializationAsync(int highSchoolId, int id, InstitutionName name, CancellationToken ct) => Change();
    public Task<bool> IsSpecializationChosenAsync(int id, CancellationToken ct) => Task.FromResult(Chosen);
    public Task<bool> DeleteSpecializationAsync(int highSchoolId, int id, CancellationToken ct) => Change();

    public Task<bool> SpecializationExistsAsync(int id, CancellationToken ct) => Task.FromResult(ParentExists);
    public Task<int> AddSchoolClassAsync(int specializationId, SchoolClass.Validated schoolClass, CancellationToken ct) => Add();
    public Task<bool> UpdateSchoolClassAsync(int specializationId, int id, SchoolClass.Validated schoolClass, CancellationToken ct) => Change();
    public Task<bool> DeleteSchoolClassAsync(int specializationId, int id, CancellationToken ct) => Change();

    private Task<int> Add()
    {
      Changes++;
      return Task.FromResult(Changes);
    }

    private Task<bool> Change()
    {
      Changes++;
      return Task.FromResult(true);
    }
  }
}
