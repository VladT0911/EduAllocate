using EduAllocate.API.Data.Queries;
using EduAllocate.Modules.AdmissionConfiguration.Domain.Workflows;
using Microsoft.AspNetCore.Http.HttpResults;

namespace EduAllocate.API.Endpoints;

public sealed record InputHighSchool(string? Name);

public static class HighSchoolsEndpoints
{
  public static void MapHighSchools(this IEndpointRouteBuilder app)
  {
    RouteGroupBuilder highSchools = app.MapGroup("/api/high-schools").WithTags("High schools");

    highSchools.MapGet("/", GetAllAsync).WithName("GetHighSchools")
        .WithSummary("Lists all high schools, with their specializations and classes.");
    highSchools.MapPost("/", AddAsync).WithName("AddHighSchool").WithSummary("Adds a high school.");
    highSchools.MapPut("/{id:int}", UpdateAsync).WithName("UpdateHighSchool").WithSummary("Updates a high school.");
    highSchools.MapDelete("/{id:int}", DeleteAsync).WithName("DeleteHighSchool")
        .WithSummary("Deletes a high school, with its specializations and classes.");
  }

  private static async Task<Ok<IReadOnlyList<HighSchoolRow>>> GetAllAsync(IHighSchoolsQuery query, CancellationToken ct) =>
      TypedResults.Ok(await query.GetAllAsync(ct));

  private static async Task<Results<Ok<int>, NotFound, ValidationProblem>> AddAsync(
      InputHighSchool input, HighSchoolWorkflow workflow, CancellationToken ct) =>
      (await workflow.SaveAsync(null, input.Name, ct)).ToResponse();

  private static async Task<Results<Ok<int>, NotFound, ValidationProblem>> UpdateAsync(
      int id, InputHighSchool input, HighSchoolWorkflow workflow, CancellationToken ct) =>
      (await workflow.SaveAsync(id, input.Name, ct)).ToResponse();

  private static async Task<Results<Ok<int>, NotFound, ValidationProblem>> DeleteAsync(
      int id, HighSchoolWorkflow workflow, CancellationToken ct) =>
      (await workflow.DeleteAsync(id, ct)).ToResponse();
}
