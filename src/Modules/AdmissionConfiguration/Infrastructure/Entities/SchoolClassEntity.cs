namespace EduAllocate.Modules.AdmissionConfiguration.Infrastructure.Entities;

/// <summary>EF entity for one database row.</summary>
public sealed class SchoolClassEntity
{
    public int Id { get; set; }
    public int SpecializationId { get; set; }
    public required string Name { get; set; }
    public int Capacity { get; set; }
}
