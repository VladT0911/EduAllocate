using System.Security.Claims;
using EduAllocate.Modules.IdentityAccess.Domain.Workflows;
using Microsoft.AspNetCore.Http.HttpResults;

namespace EduAllocate.API.Endpoints;

public static class ParentPasswordEndpoints
{
  public static void MapParentPassword(this IEndpointRouteBuilder app) =>
      app.MapPost("/api/students/{id:int}/password", GenerateAsync)
          .WithTags("Students").WithName("GenerateParentPassword")
          .WithSummary("Generates a new password for the student's parent.")
          .RequireAuthorization(StudentsEndpoints.SchoolOnly);

  private static async Task<Results<Ok<GeneratedPassword>, NotFound>> GenerateAsync(
      int id, ClaimsPrincipal user, GenerateParentPasswordWorkflow workflow, CancellationToken ct)
  {
    GeneratedPassword? generated = await workflow.ExecuteAsync(id, user.GetMiddleSchoolId()!.Value, ct);
    return generated is null ? TypedResults.NotFound() : TypedResults.Ok(generated);
  }
}
