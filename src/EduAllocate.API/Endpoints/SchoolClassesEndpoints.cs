using EduAllocate.Modules.AdmissionConfiguration.Domain;
using EduAllocate.Modules.AdmissionConfiguration.Domain.Workflows;
using Microsoft.AspNetCore.Http.HttpResults;

namespace EduAllocate.API.Endpoints;

public sealed record InputSchoolClass(string? Name, int Capacity)
{
  public SchoolClass.Unvalidated ToUnvalidated() => new(Name, Capacity);
}

public static class SchoolClassesEndpoints
{
  public static void MapSchoolClasses(this IEndpointRouteBuilder app)
  {
    RouteGroupBuilder schoolClasses = app.MapGroup("/api/specializations/{specializationId:int}/classes")
        .WithTags("School classes")
        .RequireAuthorization(Policies.AdministratorOnly);

    schoolClasses.MapPost("/", AddAsync).WithName("AddSchoolClass").WithSummary("Adds a class.");
    schoolClasses.MapPut("/{id:int}", UpdateAsync).WithName("UpdateSchoolClass").WithSummary("Updates a class.");
    schoolClasses.MapDelete("/{id:int}", DeleteAsync).WithName("DeleteSchoolClass").WithSummary("Deletes a class.");
  }

  private static async Task<Results<Ok<int>, NotFound, ValidationProblem>> AddAsync(
      int specializationId, InputSchoolClass input, SchoolClassWorkflow workflow, CancellationToken ct) =>
      (await workflow.SaveAsync(specializationId, null, input.ToUnvalidated(), ct)).ToResponse();

  private static async Task<Results<Ok<int>, NotFound, ValidationProblem>> UpdateAsync(
      int specializationId, int id, InputSchoolClass input, SchoolClassWorkflow workflow, CancellationToken ct) =>
      (await workflow.SaveAsync(specializationId, id, input.ToUnvalidated(), ct)).ToResponse();

  private static async Task<Results<Ok<int>, NotFound, ValidationProblem>> DeleteAsync(
      int specializationId, int id, SchoolClassWorkflow workflow, CancellationToken ct) =>
      (await workflow.DeleteAsync(specializationId, id, ct)).ToResponse();
}
