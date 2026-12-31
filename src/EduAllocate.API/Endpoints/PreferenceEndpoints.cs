using EduAllocate.Modules.AdmissionConfiguration.Domain;
using EduAllocate.Modules.ParentPortal.Domain;
using Microsoft.AspNetCore.Http.HttpResults;

namespace EduAllocate.API.Endpoints;

public sealed record SavePreferencesDto(List<int>? SpecializationIds, int ExpectedVersion, bool Submit);

public static class PreferenceEndpoints
{
    public static void MapPreferences(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/preferences/{studentId:int}").WithTags("Preferences")
            .RequireAuthorization(Policies.ParentOnly);
        // A parent can reach only the list of their own child.
        group.AddEndpointFilter(async (context, next) =>
            context.HttpContext.Request.RouteValues["studentId"]?.ToString()
                == context.HttpContext.User.GetStudentId()?.ToString()
                ? await next(context)
                : TypedResults.Forbid());
        group.MapGet("/", GetAsync);
        group.MapPut("/", SaveAsync);
    }

    private static async Task<Ok<PreferenceListSnapshot>> GetAsync(
        int studentId, IPreferenceListRepository repository, CancellationToken ct) =>
        TypedResults.Ok(await repository.GetAsync(studentId, ct) ?? new PreferenceListSnapshot(false, 0, []));

    private static async Task<Results<Ok<PreferencesSavedEvent>, NotFound, ValidationProblem>> SaveAsync(
        int studentId,
        SavePreferencesDto input,
        SavePreferencesWorkflow workflow,
        IPreferenceListRepository repository,
        IPreferencePeriodRepository periods,
        TimeProvider time,
        CancellationToken ct)
    {
        var hasGrades = await repository.IsEligibleAsync(studentId, ct);
        if (hasGrades is null)
            return TypedResults.NotFound();

        var window = await periods.GetAsync(ct);
        var result = await workflow.ExecuteAsync(
            new SavePreferencesCommand(studentId, input.ExpectedVersion, input.SpecializationIds ?? [], input.Submit),
            hasGrades.Value, window?.OpensAt, window?.ClosesAt, time.GetUtcNow(), ct);

        return result.Match<Results<Ok<PreferencesSavedEvent>, NotFound, ValidationProblem>>(
            saved => TypedResults.Ok(saved),
            error => TypedResults.ValidationProblem(
                new Dictionary<string, string[]> { ["preferences"] = [error.ToMessage()] }));
    }
}