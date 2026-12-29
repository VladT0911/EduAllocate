using EduAllocate.Shared.Domain;

namespace EduAllocate.Modules.StudentManagement.Domain;

public sealed record Cnp
{
    public const int Length = 13;

    public string Value { get; }

    private Cnp(string value) => Value = value;

    public static Result<Cnp, CnpError> Create(string? raw) =>
        raw is { Length: Length } && raw.All(char.IsAsciiDigit)
            ? Result<Cnp, CnpError>.Success(new Cnp(raw))
            : Result<Cnp, CnpError>.Failure(new CnpError(raw));

    public override string ToString() => Value;
}

public sealed record CnpError(string? Raw)
{
    public string ToMessage() => $"CNP must have 13 digits: '{Raw}'.";
}
