using Microsoft.EntityFrameworkCore;

namespace EduAllocate.API.Data.Queries;

internal sealed class HighSchoolsQuery(EduAllocateContext db) : IHighSchoolsQuery
{
  public async Task<IReadOnlyList<HighSchoolRow>> GetAllAsync(CancellationToken ct)
  {
    var highSchools = await db.HighSchools.AsNoTracking().OrderBy(h => h.Name).ToListAsync(ct);
    var specializations = await db.Specializations.AsNoTracking().OrderBy(s => s.Name).ToListAsync(ct);
    var schoolClasses = await db.SchoolClasses.AsNoTracking().OrderBy(c => c.Name).ToListAsync(ct);

    var specializationsByHighSchool = specializations.ToLookup(s => s.HighSchoolId);
    var classesBySpecialization = schoolClasses.ToLookup(c => c.SpecializationId);

    return [.. highSchools.Select(h => new HighSchoolRow(h.Id, h.Name,
            [.. specializationsByHighSchool[h.Id].Select(s => new SpecializationRow(s.Id, s.Name,
                classesBySpecialization[s.Id].Sum(c => c.Capacity),
                [.. classesBySpecialization[s.Id].Select(c => new SchoolClassRow(c.Id, c.Name, c.Capacity))]))]))];
  }
}
