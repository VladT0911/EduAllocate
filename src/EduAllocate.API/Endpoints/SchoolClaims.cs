using System.Security.Claims;

namespace EduAllocate.API.Endpoints;

internal static class SchoolClaims
{
  public const string MiddleSchoolId = "MiddleSchoolId";

  public const string StudentId = "StudentId";

  public static int? GetStudentId(this ClaimsPrincipal user) =>
      int.TryParse(user.FindFirstValue(StudentId), out int id) ? id : null;

  public static int? GetMiddleSchoolId(this ClaimsPrincipal user) =>
      int.TryParse(user.FindFirstValue(MiddleSchoolId), out int id) ? id : null;
}
