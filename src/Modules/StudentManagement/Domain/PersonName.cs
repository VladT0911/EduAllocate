using EduAllocate.Shared.Domain;

namespace EduAllocate.Modules.StudentManagement.Domain;

public sealed record PersonName
{
    public const int MaxLength = 100;

    public string Value { get; private init => field = value.Trim(); }

    private PersonName(string value) => Value = value;

    public static Result<PersonName, PersonNameError> Create(string? raw) =>
        !string.IsNullOrWhiteSpace(raw) && raw.Trim().Length <= MaxLength
            ? Result<PersonName, PersonNameError>.Success(new PersonName(raw))
            : Result<PersonName, PersonNameError>.Failure(new PersonNameError(raw));

    public override string ToString() => Value;
}

public sealed record PersonNameError(string? Raw)
{
    public string ToMessage() => $"Invalid name: '{Raw}'.";
}
