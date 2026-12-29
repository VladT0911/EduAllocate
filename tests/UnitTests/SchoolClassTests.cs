using EduAllocate.Modules.AdmissionConfiguration.Domain;

namespace UnitTests;

public class SchoolClassTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_NotPositiveCapacity_Fails(int value) =>
        Assert.False(Capacity.Create(value).Match(_ => true, _ => false));
}
