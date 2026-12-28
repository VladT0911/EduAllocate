namespace EduAllocate.Modules.AdmissionAllocation.Infrastructure.Entities;

/// <summary>EF entity for one database row.</summary>
public sealed class AllocationRunEntity
{
    public int Id { get; set; }
    public DateTime RunAt { get; set; }
}
