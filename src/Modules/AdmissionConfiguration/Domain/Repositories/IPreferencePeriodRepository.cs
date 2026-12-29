namespace EduAllocate.Modules.AdmissionConfiguration.Domain;

public interface IPreferencePeriodRepository
{
    Task<PreferenceWindow?> GetAsync(CancellationToken ct);
    Task SaveAsync(PreferenceWindow window, CancellationToken ct);
}