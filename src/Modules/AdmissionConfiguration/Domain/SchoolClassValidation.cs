using EduAllocate.Shared.Domain;

namespace EduAllocate.Modules.AdmissionConfiguration.Domain;

public static class SchoolClassValidation
{
    extension(SchoolClass.Unvalidated schoolClass)
    {
        public Result<SchoolClass.Validated, IReadOnlyList<SchoolClassError>> Validate() =>
            Result.Combine(
                InstitutionName.Create(schoolClass.Name)
                    .ToErrorList(e => (SchoolClassError)new SchoolClassError.InvalidName(e)),
                Capacity.Create(schoolClass.Capacity)
                    .ToErrorList(e => (SchoolClassError)new SchoolClassError.InvalidCapacity(e)),
                (name, capacity) => new SchoolClass.Validated(name, capacity));
    }
}
