using EduAllocate.API.Data.Queries;
using EduAllocate.Modules.StudentManagement.Domain.Workflows;
using Microsoft.AspNetCore.Http.HttpResults;

namespace EduAllocate.API.Endpoints;

public static class StudentsEndpoints
{
  public static void MapStudents(this IEndpointRouteBuilder app)
  {
    RouteGroupBuilder students = app.MapGroup("/api/students").WithTags("Students");

    students.MapGet("/", GetAllAsync).WithName("GetStudents").WithSummary("Lists all students.");
    students.MapPost("/", AddAsync).WithName("AddStudent").WithSummary("Adds a student.");
    students.MapPut("/{id:int}", UpdateAsync).WithName("UpdateStudent").WithSummary("Updates a student.");
  }

  private static async Task<Ok<IReadOnlyList<StudentRow>>> GetAllAsync(IStudentsQuery query, CancellationToken ct) =>
      TypedResults.Ok(await query.GetAllAsync(ct));

  private static Task<Results<Ok<StudentSavedEvent>, NotFound, ValidationProblem>> AddAsync(
      InputStudent input, SaveStudentWorkflow workflow, CancellationToken ct) =>
      SaveAsync(null, input, workflow, ct);

  private static Task<Results<Ok<StudentSavedEvent>, NotFound, ValidationProblem>> UpdateAsync(
      int id, InputStudent input, SaveStudentWorkflow workflow, CancellationToken ct) =>
      SaveAsync(id, input, workflow, ct);

  private static async Task<Results<Ok<StudentSavedEvent>, NotFound, ValidationProblem>> SaveAsync(
      int? id, InputStudent input, SaveStudentWorkflow workflow, CancellationToken ct)
  {
    var result = await workflow.ExecuteAsync(new SaveStudentCommand(id, input.ToUnvalidated()), ct);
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
