using System.Security.Claims;
using EduAllocate.API.Data;
using EduAllocate.Modules.AdmissionAllocation.Domain;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace EduAllocate.API.Endpoints;

public sealed record AllocationRowDto(
    int StudentId, string LastName, string FirstName, decimal AdmissionAverage, string Status,
    string? HighSchool, string? Specialization, string? SchoolClass);

public sealed record AllocationDto(DateTime? RunAt, IReadOnlyList<AllocationRowDto> Results);

/// <summary>RunAt and Status are null until the allocation has run.</summary>
public sealed record MyResultDto(
    DateTime? RunAt, string? Status, string? HighSchool, string? Specialization, string? SchoolClass, string? Reason);

public static class AllocationEndpoints
{
    /// <summary>Read only: the allocation is started by the system, never by a request.</summary>
    public static void MapAllocation(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/allocation").WithTags("Allocation");
        group.MapGet("/", GetAsync).RequireAuthorization(Policies.AdministratorOnly);
        group.MapGet("/mine", GetMineAsync).RequireAuthorization(Policies.ParentOnly)
            .WithSummary("Returns the result of the signed-in parent's child.");
    }

    // The student comes only from the signed-in account, never from the request.
    private static async Task<Ok<MyResultDto>> GetMineAsync(
        ClaimsPrincipal user, EduAllocateContext db, CancellationToken ct)
    {
        int studentId = user.GetStudentId()!.Value;

        var run = await db.AllocationRuns.AsNoTracking().SingleOrDefaultAsync(ct);
        if (run is null)
            return TypedResults.Ok(new MyResultDto(null, null, null, null, null, null));

        DateTime runAt = DateTime.SpecifyKind(run.RunAt, DateTimeKind.Utc);
        var result = await db.AllocationResults.AsNoTracking()
            .SingleOrDefaultAsync(r => r.StudentId == studentId, ct);

        // Students with missing grades are left out of the run, so they have no row.
        if (result is null)
            return TypedResults.Ok(new MyResultDto(runAt, "NotEligible", null, null, null,
                "Elevul nu a intrat în repartizare deoarece îi lipsesc note sau media V-VIII."));

        if (result.Status != AllocationStatus.Allocated)
            return TypedResults.Ok(new MyResultDto(runAt, result.Status.ToString(), null, null, null,
                result.Status == AllocationStatus.NotAllocatedNoPreferences
                    ? "Nu a fost transmisă o listă de opțiuni."
                    : "Nu au mai fost locuri la niciuna dintre opțiunile alese."));

        var place = await (
                from s in db.Specializations
                join h in db.HighSchools on s.HighSchoolId equals h.Id
                where s.Id == result.SpecializationId
                select new { HighSchool = h.Name, Specialization = s.Name })
            .SingleAsync(ct);
        string? className = await (
                from a in db.ClassAssignments
                join c in db.SchoolClasses on a.SchoolClassId equals c.Id
                where a.StudentId == studentId
                select c.Name)
            .SingleOrDefaultAsync(ct);

        return TypedResults.Ok(new MyResultDto(
            runAt, result.Status.ToString(), place.HighSchool, place.Specialization, className, null));
    }

    private static async Task<Ok<AllocationDto>> GetAsync(EduAllocateContext db, CancellationToken ct)
    {
        var run = await db.AllocationRuns.AsNoTracking().SingleOrDefaultAsync(ct);
        if (run is null)
            return TypedResults.Ok(new AllocationDto(null, []));

        var students = await db.Students.AsNoTracking().ToDictionaryAsync(s => s.Id, ct);
        var specializations = await db.Specializations.AsNoTracking().ToDictionaryAsync(s => s.Id, ct);
        var highSchools = await db.HighSchools.AsNoTracking().ToDictionaryAsync(h => h.Id, h => h.Name, ct);
        var classNames = await (
                from a in db.ClassAssignments
                join c in db.SchoolClasses on a.SchoolClassId equals c.Id
                select new { a.StudentId, c.Name })
            .ToDictionaryAsync(x => x.StudentId, x => x.Name, ct);

        // Rows were inserted in ranking order.
        var results = await db.AllocationResults.AsNoTracking().OrderBy(r => r.Id).ToListAsync(ct);

        return TypedResults.Ok(new AllocationDto(
            DateTime.SpecifyKind(run.RunAt, DateTimeKind.Utc),
            [.. results.Select(r =>
            {
                var student = students[r.StudentId];
                var specialization = r.SpecializationId is { } id ? specializations[id] : null;
                return new AllocationRowDto(
                    r.StudentId, student.LastName, student.FirstName, r.AdmissionAverage, r.Status.ToString(),
                    specialization is null ? null : highSchools[specialization.HighSchoolId],
                    specialization?.Name,
                    classNames.GetValueOrDefault(r.StudentId));
            })]));
    }
}
