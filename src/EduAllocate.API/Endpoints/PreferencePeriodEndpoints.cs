using EduAllocate.Modules.AdmissionConfiguration.Domain;
using EduAllocate.Modules.AdmissionConfiguration.Domain.Repositories;
using Microsoft.AspNetCore.Http.HttpResults;

namespace EduAllocate.API.Endpoints;

public sealed record PreferencePeriodDto(DateTimeOffset? OpensAt, DateTimeOffset? ClosesAt);

public static class PreferencePeriodEndpoints
{
    public static void MapPreferencePeriod(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/preference-period").WithTags("Preference period")
            .RequireAuthorization();
        group.MapGet("/", GetAsync);
        group.MapPut("/", SetAsync).RequireAuthorization(Policies.AdministratorOnly);
    }

    private static async Task<Results<Ok<PreferencePeriodDto>, NotFound>> GetAsync(
        IPreferencePeriodRepository repository, CancellationToken ct)
    {
        var window = await repository.GetAsync(ct);
        return window is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(new PreferencePeriodDto(window.OpensAt, window.ClosesAt));
    }

    private static async Task<Results<Ok<PreferencePeriodDto>, ValidationProblem>> SetAsync(
        PreferencePeriodDto input, SetPreferencePeriodWorkflow workflow, IHighSchoolsRepository allocation, CancellationToken ct)
    {
        // The allocation runs once, so the period cannot be reopened after it.
        if (await allocation.IsAllocationStartedAsync(ct))
            return TypedResults.ValidationProblem(
                new Dictionary<string, string[]> { ["period"] = ["The allocation has already run."] });

        var result = await workflow.ExecuteAsync(new(input.OpensAt, input.ClosesAt), ct);
        return result.Match<Results<Ok<PreferencePeriodDto>, ValidationProblem>>(
            saved => TypedResults.Ok(new PreferencePeriodDto(saved.OpensAt, saved.ClosesAt)),
            error => TypedResults.ValidationProblem(
                new Dictionary<string, string[]> { ["period"] = [error.ToMessage()] }));
    }
}