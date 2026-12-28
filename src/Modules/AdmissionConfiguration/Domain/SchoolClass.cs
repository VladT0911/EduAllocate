namespace AdmissionConfiguration.Domain;

public class SchoolClass
{
  private int _capacity;

  public int Id { get; set; }
  public int SpecializationId { get; set; }
  public required string Name { get; set; }

  public required int Capacity
  {
    get => _capacity;
    set
    {
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
      _capacity = value;
    }
  }
}
