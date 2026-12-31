using EduAllocate.Modules.IdentityAccess.Domain;
using Microsoft.AspNetCore.Authorization;

namespace EduAllocate.API.Endpoints;

internal static class Policies
{
  public static void AdministratorOnly(AuthorizationPolicyBuilder policy) =>
      policy.RequireRole(nameof(Role.Administrator));

  public static void ParentOnly(AuthorizationPolicyBuilder policy) =>
      policy.RequireRole(nameof(Role.Parent)).RequireClaim(SchoolClaims.StudentId);
}
