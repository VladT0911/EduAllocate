namespace EduAllocate.Modules.ClassManagement.Infrastructure.Entities;

/// <summary>EF entity for one database row.</summary>
public sealed class ClassAssignmentEntity
{
    public int Id { get; set; }
    public int AllocationRunId { get; set; }
    public int StudentId { get; set; }
    public int SchoolClassId { get; set; }
}
