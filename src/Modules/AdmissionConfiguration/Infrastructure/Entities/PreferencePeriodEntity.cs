namespace EduAllocate.Modules.AdmissionConfiguration.Infrastructure.Entities;

/// <summary>EF entity for one database row.</summary>
public sealed class PreferencePeriodEntity
{
    public int Id { get; set; }
    public DateTime OpensAt { get; set; }
    public DateTime ClosesAt { get; set; }
}
