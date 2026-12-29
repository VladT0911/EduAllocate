using System.Globalization;
using EduAllocate.Shared.Domain;

namespace EduAllocate.Modules.AdmissionConfiguration.Domain;

public sealed record Capacity
{
    public int Value { get; }

    private Capacity(int value) => Value = value;

    public static Result<Capacity, CapacityError> Create(int value) =>
        value > 0
            ? Result<Capacity, CapacityError>.Success(new Capacity(value))
            : Result<Capacity, CapacityError>.Failure(new CapacityError(value));

    public override string ToString() => Value.ToString(CultureInfo.InvariantCulture);
}

public sealed record CapacityError(int Value)
{
    public string ToMessage() => FormattableString.Invariant($"Capacity must be positive: {Value}.");
}
