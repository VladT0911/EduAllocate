using EduAllocate.Shared.Domain;

namespace EduAllocate.Modules.ParentPortal.Domain;

public sealed record PreferencesSavedEvent(int StudentId, int Version, bool IsSubmitted);

public sealed class SavePreferencesWorkflow(IPreferenceListRepository repository)
{
    public async Task<Result<PreferencesSavedEvent, PreferenceListError>> ExecuteAsync(
        SavePreferencesCommand command,
        bool hasBothExamGrades,
        DateTimeOffset? opensAt,
        DateTimeOffset? closesAt,
        DateTimeOffset now,
        CancellationToken ct)
    {
        var current = await repository.GetAsync(command.StudentId, ct);

        var check = PreferenceListRules.Validate(
            command,
            current?.IsSubmitted ?? false,
            current?.Version ?? 0,
            hasBothExamGrades,
            opensAt,
            closesAt,
            now);

        PreferenceListError? error = check.Match<PreferenceListError?>(_ => null, e => e);

        if (error is null && !await repository.SpecializationsExistAsync(command.SpecializationIds, ct))
            error = new PreferenceListError.UnknownSpecialization();

        if (error is null && !await repository.SaveAsync(command, ct))
            error = new PreferenceListError.StaleVersion();

        return error is null
            ? Result<PreferencesSavedEvent, PreferenceListError>.Success(
                new PreferencesSavedEvent(command.StudentId, command.ExpectedVersion + 1, command.Submit))
            : Result<PreferencesSavedEvent, PreferenceListError>.Failure(error);
    }
}