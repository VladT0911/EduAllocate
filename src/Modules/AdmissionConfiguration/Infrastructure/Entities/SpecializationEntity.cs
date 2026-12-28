namespace EduAllocate.Modules.AdmissionConfiguration.Infrastructure.Entities;

/// <summary>EF entity for one database row.</summary>
public sealed class SpecializationEntity
{
    public int Id { get; set; }
    public int HighSchoolId { get; set; }
    public required string Name { get; set; }
}
