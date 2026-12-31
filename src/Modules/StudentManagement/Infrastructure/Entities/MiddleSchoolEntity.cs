namespace EduAllocate.Modules.StudentManagement.Infrastructure.Entities;

/// <summary>EF entity for one database row.</summary>
public sealed class MiddleSchoolEntity
{
    public int Id { get; set; }
    public required string Name { get; set; }
}
