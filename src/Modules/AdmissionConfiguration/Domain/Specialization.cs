namespace AdmissionConfiguration.Domain;

public class Specialization
{
  public int Id { get; set; }
  public int HighSchoolId { get; set; }
  public required string Name { get; set; }
  public List<SchoolClass> SchoolClasses { get; set; } = [];

  public int AvailableSeats => SchoolClasses.Sum(schoolClass => schoolClass.Capacity);
}
