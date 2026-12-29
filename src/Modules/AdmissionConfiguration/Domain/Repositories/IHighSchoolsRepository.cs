namespace EduAllocate.Modules.AdmissionConfiguration.Domain.Repositories;

public interface IHighSchoolsRepository
{
  Task<bool> IsAllocationStartedAsync(CancellationToken ct);

  Task<int> AddHighSchoolAsync(HighSchool highSchool, CancellationToken ct);
  Task<bool> UpdateHighSchoolAsync(int id, HighSchool highSchool, CancellationToken ct);
  Task<bool> IsHighSchoolChosenAsync(int id, CancellationToken ct);
  Task<bool> DeleteHighSchoolAsync(int id, CancellationToken ct);
  Task<bool> HighSchoolExistsAsync(int id, CancellationToken ct);
  Task<int> AddSpecializationAsync(int highSchoolId, InstitutionName name, CancellationToken ct);
  Task<bool> UpdateSpecializationAsync(int highSchoolId, int id, InstitutionName name, CancellationToken ct);
  Task<bool> IsSpecializationChosenAsync(int id, CancellationToken ct);
  Task<bool> DeleteSpecializationAsync(int highSchoolId, int id, CancellationToken ct);

  Task<bool> SpecializationExistsAsync(int id, CancellationToken ct);
  Task<int> AddSchoolClassAsync(int specializationId, SchoolClass.Validated schoolClass, CancellationToken ct);
  Task<bool> UpdateSchoolClassAsync(int specializationId, int id, SchoolClass.Validated schoolClass, CancellationToken ct);
  Task<bool> DeleteSchoolClassAsync(int specializationId, int id, CancellationToken ct);
}
