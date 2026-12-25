using Microsoft.AspNetCore.Http.HttpResults;

namespace PublicApi.Endpoints.Addons;

/// <summary>
/// Factory helpers for RFC 9457 problem details error responses.
/// </summary>
public static class Problems
{
    public static ProblemHttpResult BadRequest(string? messageKey = null, string? detail = null) =>
        Create(StatusCodes.Status400BadRequest, messageKey, detail);

    public static ProblemHttpResult Unauthorized(string? messageKey = null, string? detail = null) =>
        Create(StatusCodes.Status401Unauthorized, messageKey, detail);

    public static ProblemHttpResult Forbidden(string? messageKey = null, string? detail = null) =>
        Create(StatusCodes.Status403Forbidden, messageKey, detail);

    public static ProblemHttpResult NotFound(string? messageKey = null, string? detail = null) =>
        Create(StatusCodes.Status404NotFound, messageKey, detail);

    public static ProblemHttpResult Conflict(string? messageKey = null, string? detail = null) =>
        Create(StatusCodes.Status409Conflict, messageKey, detail);

    public static ProblemHttpResult Create(int statusCode, string? messageKey = null, string? detail = null)
    {
        var problem = TypedResults.Problem(detail: detail, statusCode: statusCode);
        problem.ProblemDetails.Extensions["messageKey"] = messageKey;
        return problem;
    }
}
