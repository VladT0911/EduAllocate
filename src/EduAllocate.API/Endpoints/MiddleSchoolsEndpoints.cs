using EduAllocate.API.Data;
using EduAllocate.Modules.IdentityAccess.Domain;
using EduAllocate.Modules.IdentityAccess.Domain.Workflows;
using EduAllocate.Modules.StudentManagement.Infrastructure.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace EduAllocate.API.Endpoints;

public sealed record InputMiddleSchool(string? Name);

public static class MiddleSchoolsEndpoints
{
  public static void MapMiddleSchools(this IEndpointRouteBuilder app)
  {
    RouteGroupBuilder schools = app.MapGroup("/api/middle-schools").WithTags("Middle schools")
        .RequireAuthorization(p => p.RequireRole(nameof(Role.Administrator)));

    schools.MapGet("/", GetAllAsync).WithName("GetMiddleSchools");
    schools.MapPost("/", AddAsync).WithName("AddMiddleSchool");
    schools.MapDelete("/{id:int}", DeleteAsync).WithName("DeleteMiddleSchool")
        .WithSummary("Deletes a school with its accounts, students and preference lists.");
    schools.MapPost("/{id:int}/password", GeneratePasswordAsync).WithName("GenerateSchoolPassword");
  }

  private static async Task<Ok<List<MiddleSchoolEntity>>> GetAllAsync(EduAllocateContext db, CancellationToken ct) =>
      TypedResults.Ok(await db.MiddleSchools.AsNoTracking().OrderBy(s => s.Name).ToListAsync(ct));

  private static async Task<Results<Ok<MiddleSchoolEntity>, ValidationProblem>> AddAsync(
      InputMiddleSchool input, EduAllocateContext db, CancellationToken ct)
  {
    string name = input.Name?.Trim() ?? "";
    if (name.Length is 0 or > 100)
      return Invalid("Numele trebuie să aibă între 1 și 100 de caractere.");
    if (await db.MiddleSchools.AnyAsync(s => s.Name == name, ct))
      return Invalid("Există deja un gimnaziu cu acest nume.");

    MiddleSchoolEntity school = new() { Name = name };
    db.MiddleSchools.Add(school);
    await db.SaveChangesAsync(ct);
    return TypedResults.Ok(school);
  }

  private static async Task<Results<Ok<GeneratedPassword>, NotFound>> GeneratePasswordAsync(
      int id, GenerateSchoolPasswordWorkflow workflow, CancellationToken ct)
  {
    GeneratedPassword? generated = await workflow.ExecuteAsync(id, ct);
    return generated is null ? TypedResults.NotFound() : TypedResults.Ok(generated);
  }

  // The database cascades to the school account, students, parent accounts and preference lists.
  private static async Task<Results<NoContent, NotFound, ValidationProblem>> DeleteAsync(
      int id, EduAllocateContext db, CancellationToken ct)
  {
    if (await db.AllocationRuns.AnyAsync(ct))
      return Invalid("Gimnaziile nu mai pot fi șterse după repartizare.");

    int deleted = await db.MiddleSchools.Where(s => s.Id == id).ExecuteDeleteAsync(ct);
    return deleted == 0 ? TypedResults.NotFound() : TypedResults.NoContent();
  }

  private static ValidationProblem Invalid(string message) =>
      TypedResults.ValidationProblem(new Dictionary<string, string[]> { ["name"] = [message] });
}
