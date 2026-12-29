using EduAllocate.Shared.Domain;

namespace EduAllocate.Modules.AdmissionConfiguration.Domain;

public sealed record PreferenceWindow
{
    public DateTimeOffset OpensAt { get; }
    public DateTimeOffset ClosesAt { get; }

    private PreferenceWindow(DateTimeOffset opensAt, DateTimeOffset closesAt) =>
        (OpensAt, ClosesAt) = (opensAt, closesAt);

    public static Result<PreferenceWindow, PreferenceWindowError> Create(DateTimeOffset? opensAt, DateTimeOffset? closesAt) =>
        (opensAt, closesAt) switch
        {
            ({ } opens, { } closes) when closes > opens =>
                Result<PreferenceWindow, PreferenceWindowError>.Success(new PreferenceWindow(opens, closes)),
            ({ }, { }) => Result<PreferenceWindow, PreferenceWindowError>.Failure(new PreferenceWindowError.ClosesNotAfterOpens()),
            _ => Result<PreferenceWindow, PreferenceWindowError>.Failure(new PreferenceWindowError.MissingDate()),
        };

    public override string ToString() => FormattableString.Invariant($"{OpensAt:O} - {ClosesAt:O}");
}