namespace EduAllocate.API.Data.Queries;

public interface IHighSchoolsQuery
{
  Task<IReadOnlyList<HighSchoolRow>> GetAllAsync(CancellationToken ct);
}

public sealed record HighSchoolRow(int Id, string Name, IReadOnlyList<SpecializationRow> Specializations);
public sealed record SpecializationRow(int Id, string Name, int AvailableSeats, IReadOnlyList<SchoolClassRow> SchoolClasses);
public sealed record SchoolClassRow(int Id, string Name, int Capacity);
