using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Accounts;

// TODO: might remove
public class Me : BaseEndpoint
{
    public record MeResponse(int UserId, string Email, string UserRole);

    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app)
    {
        return app.MapGet(Tag.ToLower() + "/me", HandleAsync).WithTags(Tag);
    }

    private Ok<MeResponse> HandleAsync(ClaimsPrincipal claims)
    {
        var userId = int.TryParse(claims.FindFirstValue(ClaimTypes.NameIdentifier), out var parsedUserId)
            ? parsedUserId
            : 0;

        return TypedResults.Ok(
            new MeResponse(
                userId,
                claims.FindFirstValue(ClaimTypes.Email) ?? "",
                claims.FindFirstValue(ClaimTypes.Role) ?? ""
            )
        );
    }
}
