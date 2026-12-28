using EduAllocate.Modules.AdmissionAllocation.Domain;
namespace EduAllocate.Modules.AdmissionAllocation.Infrastructure.Entities;

/// <summary>EF entity for one database row.</summary>
public sealed class AllocationResultEntity
{
    public int Id { get; set; }
    public int AllocationRunId { get; set; }
    public int StudentId { get; set; }
    public decimal AdmissionAverage { get; set; }
    public AllocationStatus Status { get; set; }
    public int? SpecializationId { get; set; }
}
