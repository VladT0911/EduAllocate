namespace EduAllocate.Modules.ParentPortal.Infrastructure.Entities;

/// <summary>EF entity for one database row.</summary>
public sealed class PreferenceEntity
{
    public int Id { get; set; }
    public int PreferenceListId { get; set; }
    public int SpecializationId { get; set; }
    public int Priority { get; set; }
}
