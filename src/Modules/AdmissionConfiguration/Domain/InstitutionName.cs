using EduAllocate.Shared.Domain;

namespace EduAllocate.Modules.AdmissionConfiguration.Domain;

public sealed record InstitutionName
{
    public const int MaxLength = 100;

    public string Value { get; private init => field = value.Trim(); }

    private InstitutionName(string value) => Value = value;

    public static Result<InstitutionName, InstitutionNameError> Create(string? raw) =>
        !string.IsNullOrWhiteSpace(raw) && raw.Trim().Length <= MaxLength
            ? Result<InstitutionName, InstitutionNameError>.Success(new InstitutionName(raw))
            : Result<InstitutionName, InstitutionNameError>.Failure(new InstitutionNameError(raw));

    public override string ToString() => Value;
}

public sealed record InstitutionNameError(string? Raw)
{
    public string ToMessage() => $"Invalid name: '{Raw}'.";
}
