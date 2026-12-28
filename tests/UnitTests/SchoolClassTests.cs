using AdmissionConfiguration.Domain;

namespace UnitTests;

public class SchoolClassTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Capacity_IsRejected_WhenNotPositive(int capacity)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new SchoolClass { Name = "9A", Capacity = capacity });
    }

    [Fact]
    public void Capacity_KeepsOldValue_WhenNewValueIsRejected()
    {
        var schoolClass = new SchoolClass { Name = "9A", Capacity = 28 };

        Assert.Throws<ArgumentOutOfRangeException>(() => schoolClass.Capacity = 0);

        Assert.Equal(28, schoolClass.Capacity);
    }
}
