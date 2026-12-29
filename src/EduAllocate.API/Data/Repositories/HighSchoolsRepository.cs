using EduAllocate.Modules.AdmissionConfiguration.Domain;
using EduAllocate.Modules.AdmissionConfiguration.Domain.Repositories;
using EduAllocate.Modules.AdmissionConfiguration.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace EduAllocate.API.Data.Repositories;

public sealed class HighSchoolsRepository(EduAllocateContext db) : IHighSchoolsRepository
{
  public Task<bool> IsAllocationStartedAsync(CancellationToken ct) => db.AllocationRuns.AnyAsync(ct);

  public async Task<int> AddHighSchoolAsync(HighSchool highSchool, CancellationToken ct)
  {
    var row = new HighSchoolEntity { Name = highSchool.Name.Value };
    db.HighSchools.Add(row);
    await db.SaveChangesAsync(ct);
    return row.Id;
  }

  public async Task<bool> UpdateHighSchoolAsync(int id, HighSchool highSchool, CancellationToken ct)
  {
    HighSchoolEntity? row = await db.HighSchools.FirstOrDefaultAsync(h => h.Id == id, ct);
    if (row is null)
      return false;

    row.Name = highSchool.Name.Value;
    await db.SaveChangesAsync(ct);
    return true;
  }

  public Task<bool> IsHighSchoolChosenAsync(int id, CancellationToken ct) =>
      db.Preferences.AnyAsync(p => db.Specializations.Any(s => s.Id == p.SpecializationId && s.HighSchoolId == id), ct);

  public async Task<bool> DeleteHighSchoolAsync(int id, CancellationToken ct) =>
      await db.HighSchools.Where(h => h.Id == id).ExecuteDeleteAsync(ct) > 0;

  public Task<bool> HighSchoolExistsAsync(int id, CancellationToken ct) =>
        db.HighSchools.AnyAsync(h => h.Id == id, ct);

  public async Task<int> AddSpecializationAsync(int highSchoolId, InstitutionName name, CancellationToken ct)
  {
    var row = new SpecializationEntity { HighSchoolId = highSchoolId, Name = name.Value };
    db.Specializations.Add(row);
    await db.SaveChangesAsync(ct);
    return row.Id;
  }

  public async Task<bool> UpdateSpecializationAsync(int highSchoolId, int id, InstitutionName name, CancellationToken ct)
  {
    SpecializationEntity? row = await db.Specializations
        .FirstOrDefaultAsync(s => s.Id == id && s.HighSchoolId == highSchoolId, ct);
    if (row is null)
      return false;

    row.Name = name.Value;
    await db.SaveChangesAsync(ct);
    return true;
  }

  public Task<bool> IsSpecializationChosenAsync(int id, CancellationToken ct) =>
      db.Preferences.AnyAsync(p => p.SpecializationId == id, ct);

  public async Task<bool> DeleteSpecializationAsync(int highSchoolId, int id, CancellationToken ct) =>
      await db.Specializations.Where(s => s.Id == id && s.HighSchoolId == highSchoolId).ExecuteDeleteAsync(ct) > 0;


  public Task<bool> SpecializationExistsAsync(int id, CancellationToken ct) =>
      db.Specializations.AnyAsync(s => s.Id == id, ct);

  public async Task<int> AddSchoolClassAsync(int specializationId, SchoolClass.Validated schoolClass, CancellationToken ct)
  {
    var row = new SchoolClassEntity
    {
      SpecializationId = specializationId,
      Name = schoolClass.Name.Value,
      Capacity = schoolClass.Capacity.Value,
    };
    db.SchoolClasses.Add(row);
    await db.SaveChangesAsync(ct);
    return row.Id;
  }

  public async Task<bool> UpdateSchoolClassAsync(
      int specializationId, int id, SchoolClass.Validated schoolClass, CancellationToken ct)
  {
    SchoolClassEntity? row = await db.SchoolClasses
        .FirstOrDefaultAsync(c => c.Id == id && c.SpecializationId == specializationId, ct);
    if (row is null)
      return false;

    row.Name = schoolClass.Name.Value;
    row.Capacity = schoolClass.Capacity.Value;
    await db.SaveChangesAsync(ct);
    return true;
  }

  public async Task<bool> DeleteSchoolClassAsync(int specializationId, int id, CancellationToken ct) =>
      await db.SchoolClasses.Where(c => c.Id == id && c.SpecializationId == specializationId).ExecuteDeleteAsync(ct) > 0;
}
