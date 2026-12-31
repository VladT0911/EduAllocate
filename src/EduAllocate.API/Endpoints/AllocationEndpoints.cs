using EduAllocate.API.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace EduAllocate.API.Endpoints;

public sealed record AllocationRowDto(
    int StudentId, string LastName, string FirstName, decimal AdmissionAverage, string Status,
    string? HighSchool, string? Specialization, string? SchoolClass);

public sealed record AllocationDto(DateTime? RunAt, IReadOnlyList<AllocationRowDto> Results);

public static class AllocationEndpoints
{
    /// <summary>Read only: the allocation is started by the system, never by a request.</summary>
    public static void MapAllocation(this IEndpointRouteBuilder app) =>
        app.MapGroup("/api/allocation").WithTags("Allocation").MapGet("/", GetAsync)
            .RequireAuthorization(Policies.AdministratorOnly);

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
