using EduAllocate.Modules.AdmissionConfiguration.Domain;

namespace UnitTests;

public class SpecializationTests
{
    private static SchoolClass.Validated Class(string name, int capacity) =>
        new SchoolClass.Unvalidated(name, capacity)
            .Validate()
            .Match(valid => valid, _ => throw new InvalidOperationException());

    private static Specialization Build(params SchoolClass.Validated[] classes) =>
        InstitutionName.Create("Mate-Info")
            .Match(name => new Specialization(name, classes), _ => throw new InvalidOperationException());

    [Fact]
    public void AvailableSeats_TwoClasses_IsSumOfCapacities() =>
        Assert.Equal(54, Build(Class("9A", 28), Class("9B", 26)).AvailableSeats);

    [Fact]
    public void AvailableSeats_NoClasses_IsZero() => Assert.Equal(0, Build().AvailableSeats);
}
