using EduAllocate.Modules.AdmissionConfiguration.Domain.Workflows;
using Microsoft.AspNetCore.Http.HttpResults;

namespace EduAllocate.API.Endpoints;

public sealed record InputSpecialization(string? Name);

public static class SpecializationsEndpoints
{
  public static void MapSpecializations(this IEndpointRouteBuilder app)
  {
    RouteGroupBuilder specializations = app.MapGroup("/api/high-schools/{highSchoolId:int}/specializations")
        .WithTags("Specializations")
        .RequireAuthorization(Policies.AdministratorOnly);

    specializations.MapPost("/", AddAsync).WithName("AddSpecialization").WithSummary("Adds a specialization.");
    specializations.MapPut("/{id:int}", UpdateAsync).WithName("UpdateSpecialization").WithSummary("Updates a specialization.");
    specializations.MapDelete("/{id:int}", DeleteAsync).WithName("DeleteSpecialization")
        .WithSummary("Deletes a specialization, with its classes.");
  }

  private static async Task<Results<Ok<int>, NotFound, ValidationProblem>> AddAsync(
      int highSchoolId, InputSpecialization input, SpecializationWorkflow workflow, CancellationToken ct) =>
      (await workflow.SaveAsync(highSchoolId, null, input.Name, ct)).ToResponse();

  private static async Task<Results<Ok<int>, NotFound, ValidationProblem>> UpdateAsync(
      int highSchoolId, int id, InputSpecialization input, SpecializationWorkflow workflow, CancellationToken ct) =>
      (await workflow.SaveAsync(highSchoolId, id, input.Name, ct)).ToResponse();

  private static async Task<Results<Ok<int>, NotFound, ValidationProblem>> DeleteAsync(
      int highSchoolId, int id, SpecializationWorkflow workflow, CancellationToken ct) =>
      (await workflow.DeleteAsync(highSchoolId, id, ct)).ToResponse();
}
