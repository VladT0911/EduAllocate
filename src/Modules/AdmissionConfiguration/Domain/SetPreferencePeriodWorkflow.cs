using EduAllocate.Shared.Domain;

namespace EduAllocate.Modules.AdmissionConfiguration.Domain;

public sealed record SetPreferencePeriodCommand(DateTimeOffset? OpensAt, DateTimeOffset? ClosesAt);

public sealed record PreferencePeriodSetEvent(DateTimeOffset OpensAt, DateTimeOffset ClosesAt);

public sealed class SetPreferencePeriodWorkflow(IPreferencePeriodRepository repository)
{
    public async Task<Result<PreferencePeriodSetEvent, PreferenceWindowError>> ExecuteAsync(
        SetPreferencePeriodCommand command, CancellationToken ct)
    {
        var window = PreferenceWindow.Create(command.OpensAt, command.ClosesAt);
        await window.Match(w => repository.SaveAsync(w, ct), _ => Task.CompletedTask);
        return window.Map(w => new PreferencePeriodSetEvent(w.OpensAt, w.ClosesAt));
    }
}