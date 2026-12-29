using EduAllocate.Modules.AdmissionConfiguration.Domain.Repositories;
using EduAllocate.Shared.Domain;

namespace EduAllocate.Modules.AdmissionConfiguration.Domain.Workflows;

public sealed class HighSchoolWorkflow(IHighSchoolsRepository repository)
{
  public async Task<Result<int, ConfigurationError>> SaveAsync(int? id, string? name, CancellationToken ct)
  {
    if (await repository.IsAllocationStartedAsync(ct))
      return Failed(new ConfigurationError.AllocationStarted());

    return await InstitutionName.Create(name).Match(
        validName => StoreAsync(id, new HighSchool(validName), ct),
        error => Task.FromResult(Failed(new ConfigurationError.InvalidData([error.ToMessage()]))));
  }

  public async Task<Result<int, ConfigurationError>> DeleteAsync(int id, CancellationToken ct)
  {
    if (await repository.IsAllocationStartedAsync(ct))
      return Failed(new ConfigurationError.AllocationStarted());

    if (await repository.IsHighSchoolChosenAsync(id, ct))
      return Failed(new ConfigurationError.ChosenByParent());

    return await repository.DeleteHighSchoolAsync(id, ct)
        ? Done(id)
        : Failed(new ConfigurationError.NotFound(id));
  }

  private async Task<Result<int, ConfigurationError>> StoreAsync(int? id, HighSchool highSchool, CancellationToken ct)
  {
    if (id is null)
      return Done(await repository.AddHighSchoolAsync(highSchool, ct));

    return await repository.UpdateHighSchoolAsync(id.Value, highSchool, ct)
        ? Done(id.Value)
        : Failed(new ConfigurationError.NotFound(id.Value));
  }

  private static Result<int, ConfigurationError> Done(int id) =>
      Result<int, ConfigurationError>.Success(id);

  private static Result<int, ConfigurationError> Failed(ConfigurationError error) =>
      Result<int, ConfigurationError>.Failure(error);
}
