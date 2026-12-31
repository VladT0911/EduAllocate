using System.Security.Claims;

namespace EduAllocate.API.Endpoints;

internal static class SchoolClaims
{
  public const string MiddleSchoolId = "MiddleSchoolId";

  public static int? GetMiddleSchoolId(this ClaimsPrincipal user) =>
      int.TryParse(user.FindFirstValue(MiddleSchoolId), out int id) ? id : null;
}
