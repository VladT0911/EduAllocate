using System.Security.Claims;
using EduAllocate.API.Data.Queries;
using EduAllocate.Modules.IdentityAccess.Domain;
using Microsoft.AspNetCore.Authorization;
using EduAllocate.Modules.StudentManagement.Domain.Workflows;
using Microsoft.AspNetCore.Http.HttpResults;

namespace EduAllocate.API.Endpoints;

public static class StudentsEndpoints
{
  internal static void SchoolOnly(AuthorizationPolicyBuilder policy) =>
      policy.RequireRole(nameof(Role.MiddleSchoolAdministrator)).RequireClaim(SchoolClaims.MiddleSchoolId);

  public static void MapStudents(this IEndpointRouteBuilder app)
  {
    RouteGroupBuilder students = app.MapGroup("/api/students").WithTags("Students");

    students.MapGet("/", GetAllAsync).WithName("GetStudents").WithSummary("Lists the students of the signed-in school administrator.")
        .RequireAuthorization(SchoolOnly);
    students.MapGet("/mine", GetMineAsync).WithName("GetMyStudent").WithSummary("Returns the signed-in parent's child.")
        .RequireAuthorization(Policies.ParentOnly);
    students.MapPost("/", AddAsync).WithName("AddStudent").WithSummary("Adds a student.")
        .RequireAuthorization(SchoolOnly);
    students.MapPut("/{id:int}", UpdateAsync).WithName("UpdateStudent").WithSummary("Updates a student.")
        .RequireAuthorization(SchoolOnly);
  }

  private static async Task<Ok<IReadOnlyList<StudentRow>>> GetAllAsync(
      ClaimsPrincipal user, IStudentsQuery query, CancellationToken ct) =>
      TypedResults.Ok(await query.GetAllAsync(user.GetMiddleSchoolId()!.Value, ct));

  // The student comes only from the signed-in account, never from the request.
  private static async Task<Results<Ok<StudentRow>, NotFound>> GetMineAsync(
      ClaimsPrincipal user, IStudentsQuery query, CancellationToken ct)
  {
    IReadOnlyList<StudentRow> students = await query.GetAllAsync(null, ct);
    StudentRow? student = students.FirstOrDefault(s => s.Id == user.GetStudentId());

    return student is null ? TypedResults.NotFound() : TypedResults.Ok(student);
  }

  private static Task<Results<Ok<StudentSavedEvent>, NotFound, ValidationProblem>> AddAsync(
      InputStudent input, ClaimsPrincipal user, SaveStudentWorkflow workflow, CancellationToken ct) =>
      SaveAsync(null, user.GetMiddleSchoolId()!.Value, input, workflow, ct);

  private static Task<Results<Ok<StudentSavedEvent>, NotFound, ValidationProblem>> UpdateAsync(
      int id, InputStudent input, ClaimsPrincipal user, SaveStudentWorkflow workflow, CancellationToken ct) =>
      SaveAsync(id, user.GetMiddleSchoolId()!.Value, input, workflow, ct);

  private static async Task<Results<Ok<StudentSavedEvent>, NotFound, ValidationProblem>> SaveAsync(
      int? id, int middleSchoolId, InputStudent input, SaveStudentWorkflow workflow, CancellationToken ct)
  {
    var result = await workflow.ExecuteAsync(new SaveStudentCommand(id, middleSchoolId, input.ToUnvalidated()), ct);
    return result.Match<Results<Ok<StudentSavedEvent>, NotFound, ValidationProblem>>(
        saved => TypedResults.Ok(saved),
        error => error is SaveStudentError.StudentNotFound
            ? TypedResults.NotFound()
            : TypedResults.ValidationProblem(new Dictionary<string, string[]>
            {
              [error.GetType().Name] = [.. error.ToMessages()],
            }));
  }
}
