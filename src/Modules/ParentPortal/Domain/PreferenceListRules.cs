using EduAllocate.Shared.Domain;

namespace EduAllocate.Modules.ParentPortal.Domain;

// Prima specializare din listă are prioritatea 1 (cea mai importantă).
public sealed record SavePreferencesCommand(
    int StudentId, int ExpectedVersion, IReadOnlyList<int> SpecializationIds, bool Submit)
{
    public IEnumerable<PreferenceChoice> ToChoices() =>
        SpecializationIds.Select((id, index) => new PreferenceChoice(id, index + 1));
}

public sealed record PreferenceChoice(int SpecializationId, int Priority);

public static class PreferenceListRules
{
    public static Result<SavePreferencesCommand, PreferenceListError> Validate(
        SavePreferencesCommand command,
        bool alreadySubmitted,
        int currentVersion,
        bool hasBothExamGrades, // nota la română și la matematică, indiferent de valoare
        DateTimeOffset? opensAt, // null dacă perioada nu e stabilită
        DateTimeOffset? closesAt,
        DateTimeOffset now)
    {
        PreferenceListError? error = null;

        if (opensAt is null || closesAt is null || now < opensAt || now >= closesAt)
            error = new PreferenceListError.PeriodClosed();
        else if (alreadySubmitted)
            error = new PreferenceListError.AlreadySubmitted();
        else if (command.ExpectedVersion != currentVersion)
            error = new PreferenceListError.StaleVersion();
        else if (command.SpecializationIds.Distinct().Count() != command.SpecializationIds.Count)
            error = new PreferenceListError.DuplicateSpecialization();
        else if (command.Submit && command.SpecializationIds.Count == 0)
            error = new PreferenceListError.EmptyList();
        else if (command.Submit && !hasBothExamGrades)
            error = new PreferenceListError.MissingExamGrade();

        return error is null
            ? Result<SavePreferencesCommand, PreferenceListError>.Success(command)
            : Result<SavePreferencesCommand, PreferenceListError>.Failure(error);
    }
}