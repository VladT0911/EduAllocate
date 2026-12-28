namespace EduAllocate.Modules.ParentPortal.Infrastructure.Entities;

/// <summary>EF entity for one database row.</summary>
public sealed class PreferenceListEntity
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public bool IsSubmitted { get; set; }
    public int Version { get; set; }
}
