using EduAllocate.Modules.AdmissionConfiguration.Domain;

namespace UnitTests;

public class PreferenceWindowTests
{
    private static readonly DateTimeOffset Opens = new(2027, 7, 1, 8, 0, 0, TimeSpan.Zero);

    private static bool IsValid(DateTimeOffset? closes) =>
        PreferenceWindow.Create(Opens, closes).Match(_ => true, _ => false);

    [Fact]
    public void Create_ClosesAfterOpens_Succeeds() => Assert.True(IsValid(Opens.AddDays(7)));

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_ClosesNotAfterOpens_Fails(int days) => Assert.False(IsValid(Opens.AddDays(days)));

    [Fact]
    public void Create_MissingDate_Fails() => Assert.False(IsValid(null));
}