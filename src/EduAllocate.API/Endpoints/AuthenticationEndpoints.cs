using System.Security.Claims;
using EduAllocate.Modules.IdentityAccess.Domain;
using EduAllocate.Modules.IdentityAccess.Domain.Workflows;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http.HttpResults;

namespace EduAllocate.API.Endpoints;

public sealed record InputLogin(string? Username, string? Password);
public sealed record CurrentUser(string Username, string Role);

public static class AuthenticationEndpoints
{
  public static void MapAuthentication(this IEndpointRouteBuilder app)
  {
    RouteGroupBuilder authentication = app.MapGroup("/api/auth").WithTags("Authentication");

    authentication.MapPost("/login", LoginAsync).WithName("Login").WithSummary("Signs the user in.");
    authentication.MapPost("/logout", Logout).WithName("Logout").WithSummary("Signs the user out.");
    authentication.MapGet("/me", GetCurrentUser).WithName("GetCurrentUser")
        .WithSummary("Returns the signed-in user.").RequireAuthorization();
  }

  private static async Task<Results<Ok<CurrentUser>, UnauthorizedHttpResult>> LoginAsync(
      InputLogin input, LoginWorkflow workflow, HttpContext context, CancellationToken ct)
  {
    Account? account = await workflow.ExecuteAsync(input.Username, input.Password, ct);
    if (account is null)
      return TypedResults.Unauthorized();

    await context.SignInAsync(ToPrincipal(account));
    return TypedResults.Ok(new CurrentUser(account.Username, account.Role.ToString()));
  }

  private static SignOutHttpResult Logout() => TypedResults.SignOut();

  private static Ok<CurrentUser> GetCurrentUser(ClaimsPrincipal user) =>
      TypedResults.Ok(new CurrentUser(
          user.FindFirstValue(ClaimTypes.Name)!, user.FindFirstValue(ClaimTypes.Role)!));

  private static ClaimsPrincipal ToPrincipal(Account account)
  {
    List<Claim> claims =
    [
        new(ClaimTypes.Name, account.Username),
            new(ClaimTypes.Role, account.Role.ToString()),
        ];

    if (account.StudentId is int studentId)
      claims.Add(new Claim(SchoolClaims.StudentId, studentId.ToString()));

    if (account.MiddleSchoolId is int middleSchoolId)
      claims.Add(new Claim(SchoolClaims.MiddleSchoolId, middleSchoolId.ToString()));

    return new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
  }
}
