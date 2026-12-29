using System.Globalization;
using EduAllocate.Shared.Domain;

namespace EduAllocate.Modules.StudentManagement.Domain;

public sealed record Grade
{
    public const decimal Minimum = 1m;
    public const decimal Maximum = 10m;
    public const int Scale = 2;

    public decimal Value { get; private init => field = Normalize(value); }

    private Grade(decimal value) => Value = value;

    public static Result<Grade, GradeError> Create(decimal value) =>
        Normalize(value) is >= Minimum and <= Maximum
            ? Result<Grade, GradeError>.Success(new Grade(value))
            : Result<Grade, GradeError>.Failure(new GradeError(value));

    /// <summary>The average is truncated, not rounded: 9.15 and 9.20 give 9.17.</summary>
    public static Grade Average(Grade first, Grade second) =>
        new(Math.Truncate((first.Value + second.Value) * 50) / 100);

    public override string ToString() => Value.ToString("0.##", CultureInfo.InvariantCulture);

    private static decimal Normalize(decimal value) => decimal.Round(value, Scale, MidpointRounding.AwayFromZero);
}

public sealed record GradeError(decimal Value)
{
    public string ToMessage() => FormattableString.Invariant($"Grade must be between 1 and 10: {Value}.");
}
