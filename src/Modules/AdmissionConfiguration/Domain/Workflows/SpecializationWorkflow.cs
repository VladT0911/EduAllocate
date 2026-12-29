using EduAllocate.Modules.AdmissionConfiguration.Domain.Repositories;
using EduAllocate.Shared.Domain;

namespace EduAllocate.Modules.AdmissionConfiguration.Domain.Workflows;

public sealed class SpecializationWorkflow(IHighSchoolsRepository repository)
{
  public async Task<Result<int, ConfigurationError>> SaveAsync(
      int highSchoolId, int? id, string? name, CancellationToken ct)
  {
    if (await repository.IsAllocationStartedAsync(ct))
      return Failed(new ConfigurationError.AllocationStarted());

    return await InstitutionName.Create(name).Match(
        validName => StoreAsync(highSchoolId, id, validName, ct),
        error => Task.FromResult(Failed(new ConfigurationError.InvalidData([error.ToMessage()]))));
  }

  public async Task<Result<int, ConfigurationError>> DeleteAsync(int highSchoolId, int id, CancellationToken ct)
  {
    if (await repository.IsAllocationStartedAsync(ct))
      return Failed(new ConfigurationError.AllocationStarted());

    if (await repository.IsSpecializationChosenAsync(id, ct))
      return Failed(new ConfigurationError.ChosenByParent());

    return await repository.DeleteSpecializationAsync(highSchoolId, id, ct)
        ? Done(id)
        : Failed(new ConfigurationError.NotFound(id));
  }

  private async Task<Result<int, ConfigurationError>> StoreAsync(
      int highSchoolId, int? id, InstitutionName name, CancellationToken ct)
  {
    if (id is null)
      return await repository.HighSchoolExistsAsync(highSchoolId, ct)
          ? Done(await repository.AddSpecializationAsync(highSchoolId, name, ct))
          : Failed(new ConfigurationError.NotFound(highSchoolId));

    return await repository.UpdateSpecializationAsync(highSchoolId, id.Value, name, ct)
        ? Done(id.Value)
        : Failed(new ConfigurationError.NotFound(id.Value));
  }

  private static Result<int, ConfigurationError> Done(int id) =>
      Result<int, ConfigurationError>.Success(id);

  private static Result<int, ConfigurationError> Failed(ConfigurationError error) =>
      Result<int, ConfigurationError>.Failure(error);
}
