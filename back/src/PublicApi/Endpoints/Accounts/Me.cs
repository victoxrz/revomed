using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Accounts;

public class Me : BaseEndpoint
{
    public record MeResponse(int UserId, string Email, string Phone, string UserRole);

    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app) =>
        app.MapGet(Tag.ToLower() + "/me", HandleAsync);

    private Ok<MeResponse> HandleAsync(ClaimsPrincipal claims)
    {
        _ = int.TryParse(claims.FindFirstValue(ClaimTypes.NameIdentifier), out int parsedUserId);

        return TypedResults.Ok(
            new MeResponse(
                parsedUserId,
                claims.FindFirstValue(ClaimTypes.Email) ?? string.Empty,
                claims.FindFirstValue(ClaimTypes.MobilePhone) ?? string.Empty,
                claims.FindFirstValue(ClaimTypes.Role) ?? string.Empty
            )
        );
    }
}
