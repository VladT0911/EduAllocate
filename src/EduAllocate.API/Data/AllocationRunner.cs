using EduAllocate.Modules.AdmissionAllocation.Domain;
using EduAllocate.Modules.AdmissionAllocation.Infrastructure.Entities;
using EduAllocate.Modules.ClassManagement.Domain;
using EduAllocate.Modules.ClassManagement.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace EduAllocate.API.Data;

public sealed class AllocationRunner(EduAllocateContext db, TimeProvider clock)
{
    // There can be only one run: a second insert with the same primary key fails.
    private const int RunId = 1;

    /// <summary>Allocates students and forms classes, once, after the preference period has closed.</summary>
    public async Task RunIfDueAsync(CancellationToken ct)
    {
        if (await db.AllocationRuns.AnyAsync(ct))
            return;

        DateTime now = clock.GetUtcNow().UtcDateTime;
        var period = await db.PreferencePeriod.AsNoTracking().SingleOrDefaultAsync(ct);
        if (period is null || now < period.ClosesAt)
            return;

        var students = await db.Students.AsNoTracking()
            .Where(s => s.RomanianGrade != null && s.MathGrade != null && s.MiddleSchoolAverage != null)
            .ToListAsync(ct);

        var choices = (await (
                from list in db.PreferenceLists
                where list.IsSubmitted
                join preference in db.Preferences on list.Id equals preference.PreferenceListId
                select new { list.StudentId, preference.SpecializationId, preference.Priority })
            .ToListAsync(ct))
            .OrderBy(x => x.Priority)
            .ToLookup(x => x.StudentId, x => x.SpecializationId);

        var classes = (await db.SchoolClasses.AsNoTracking().ToListAsync(ct))
            .OrderBy(c => c.Name, StringComparer.Ordinal).ThenBy(c => c.Id)
            .ToLookup(c => c.SpecializationId);

        var allocations = AllocationEngine.Allocate(
            [.. students.Select(s => new Candidate(
                s.Id,
                s.AdmissionAverage ?? throw new InvalidDataException($"Student {s.Id} has no admission average."),
                s.MiddleSchoolAverage,
                s.RomanianGrade!.Value,
                s.MathGrade!.Value,
                [.. choices[s.Id]]))],
            classes.ToDictionary(g => g.Key, g => g.Sum(c => c.Capacity)));

        db.AllocationRuns.Add(new AllocationRunEntity { Id = RunId, RunAt = now });
        db.AllocationResults.AddRange(allocations.Select(a => new AllocationResultEntity
        {
            AllocationRunId = RunId,
            StudentId = a.StudentId,
            AdmissionAverage = a.AdmissionAverage,
            Status = a.Status,
            SpecializationId = a.SpecializationId,
        }));

        foreach (var group in allocations.Where(a => a.SpecializationId is not null).GroupBy(a => a.SpecializationId!.Value))
        {
            var placements = ClassFormation.Form(
                [.. group.Select(a => a.StudentId)],
                [.. classes[group.Key].Select(c => new ClassSeats(c.Id, c.Capacity))]);

            db.ClassAssignments.AddRange(placements.Select(p => new ClassAssignmentEntity
            {
                AllocationRunId = RunId,
                StudentId = p.StudentId,
                SchoolClassId = p.SchoolClassId,
            }));
        }

        // A single save: the run, the results and the classes are stored together or not at all.
        await db.SaveChangesAsync(ct);
    }
}
