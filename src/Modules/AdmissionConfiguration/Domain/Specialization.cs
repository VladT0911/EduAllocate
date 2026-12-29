namespace EduAllocate.Modules.AdmissionConfiguration.Domain;

public sealed record Specialization(InstitutionName Name, IReadOnlyList<SchoolClass.Validated> SchoolClasses)
{
    public int AvailableSeats => SchoolClasses.Sum(c => c.Capacity.Value);
}
