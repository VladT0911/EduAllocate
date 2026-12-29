using EduAllocate.Modules.AdmissionConfiguration.Domain.Repositories;
using EduAllocate.Shared.Domain;

namespace EduAllocate.Modules.AdmissionConfiguration.Domain.Workflows;

public sealed class SchoolClassWorkflow(IHighSchoolsRepository repository)
{
  public async Task<Result<int, ConfigurationError>> SaveAsync(
      int specializationId, int? id, SchoolClass.Unvalidated schoolClass, CancellationToken ct)
  {
    if (await repository.IsAllocationStartedAsync(ct))
      return Failed(new ConfigurationError.AllocationStarted());

    return await schoolClass.Validate().Match(
        validClass => StoreAsync(specializationId, id, validClass, ct),
        errors => Task.FromResult(Failed(
            new ConfigurationError.InvalidData([.. errors.Select(error => error.ToMessage())]))));
  }

  public async Task<Result<int, ConfigurationError>> DeleteAsync(int specializationId, int id, CancellationToken ct)
  {
    if (await repository.IsAllocationStartedAsync(ct))
      return Failed(new ConfigurationError.AllocationStarted());

    return await repository.DeleteSchoolClassAsync(specializationId, id, ct)
        ? Done(id)
        : Failed(new ConfigurationError.NotFound(id));
  }

  private async Task<Result<int, ConfigurationError>> StoreAsync(
      int specializationId, int? id, SchoolClass.Validated schoolClass, CancellationToken ct)
  {
    if (id is null)
      return await repository.SpecializationExistsAsync(specializationId, ct)
          ? Done(await repository.AddSchoolClassAsync(specializationId, schoolClass, ct))
          : Failed(new ConfigurationError.NotFound(specializationId));

    return await repository.UpdateSchoolClassAsync(specializationId, id.Value, schoolClass, ct)
        ? Done(id.Value)
        : Failed(new ConfigurationError.NotFound(id.Value));
  }

  private static Result<int, ConfigurationError> Done(int id) =>
      Result<int, ConfigurationError>.Success(id);

  private static Result<int, ConfigurationError> Failed(ConfigurationError error) =>
      Result<int, ConfigurationError>.Failure(error);
}
