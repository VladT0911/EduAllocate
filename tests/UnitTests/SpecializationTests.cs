using AdmissionConfiguration.Domain;

namespace UnitTests;

public class SpecializationTests
{
  [Fact]
  public void AvailableSeats_IsSumOfClassCapacities()
  {
    var specialization = new Specialization { Name = "Mate-Info" };
    specialization.SchoolClasses.Add(new SchoolClass { Name = "9A", Capacity = 28 });
    specialization.SchoolClasses.Add(new SchoolClass { Name = "9B", Capacity = 26 });

    Assert.Equal(54, specialization.AvailableSeats);
  }

  [Fact]
  public void AvailableSeats_IsZero_WhenThereAreNoClasses()
  {
    var specialization = new Specialization { Name = "Mate-Info" };

    Assert.Equal(0, specialization.AvailableSeats);
  }
}
