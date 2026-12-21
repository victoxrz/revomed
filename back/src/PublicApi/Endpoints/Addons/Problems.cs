using Microsoft.AspNetCore.Http.HttpResults;

namespace PublicApi.Endpoints.Addons;

/// <summary>
/// Factory helpers for RFC 9457 problem details error responses.
/// </summary>
public static class Problems
{
    public static ProblemHttpResult BadRequest(string? detail = null) =>
        Create(StatusCodes.Status400BadRequest, detail);

    public static ProblemHttpResult Unauthorized(string? detail = null) =>
        Create(StatusCodes.Status401Unauthorized, detail);

    public static ProblemHttpResult Forbidden(string? detail = null) =>
        Create(StatusCodes.Status403Forbidden, detail);

    public static ProblemHttpResult NotFound(string? detail = null) =>
        Create(StatusCodes.Status404NotFound, detail);

    public static ProblemHttpResult Conflict(string? detail = null) =>
        Create(StatusCodes.Status409Conflict, detail);

    public static ProblemHttpResult Create(int statusCode, string? detail = null) =>
        TypedResults.Problem(detail: detail, statusCode: statusCode);
}
