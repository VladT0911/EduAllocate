using EduAllocate.Modules.AdmissionConfiguration.Domain.Workflows;
using EduAllocate.Shared.Domain;
using Microsoft.AspNetCore.Http.HttpResults;

namespace EduAllocate.API.Endpoints;

internal static class ConfigurationResponses
{
  public static Results<Ok<int>, NotFound, ValidationProblem> ToResponse(this Result<int, ConfigurationError> result) =>
      result.Match<Results<Ok<int>, NotFound, ValidationProblem>>(
          id => TypedResults.Ok(id),
          error => error is ConfigurationError.NotFound
              ? TypedResults.NotFound()
              : TypedResults.ValidationProblem(new Dictionary<string, string[]>
              {
                [error.GetType().Name] = [.. error.ToMessages()],
              }));
}
