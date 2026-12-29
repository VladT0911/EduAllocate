namespace EduAllocate.Modules.ParentPortal.Domain;

public sealed record PreferenceListSnapshot(
    bool IsSubmitted, int Version, IReadOnlyList<int> SpecializationIds);

public interface IPreferenceListRepository
{
    /// <summary>Returns null when the student has no saved list yet.</summary>
    Task<PreferenceListSnapshot?> GetAsync(int studentId, CancellationToken ct);

    /// <summary>Returns null when the student does not exist.</summary>
    Task<bool?> HasBothExamGradesAsync(int studentId, CancellationToken ct);

    Task<bool> SpecializationsExistAsync(IReadOnlyList<int> ids, CancellationToken ct);

    /// <summary>Returns false when a newer version was saved in the meantime.</summary>
    Task<bool> SaveAsync(SavePreferencesCommand command, CancellationToken ct);
}