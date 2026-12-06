using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http.HttpResults;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Accounts;

public class Logout : BaseEndpoint
{
    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app)
    {
        // Allow anonymous: an expired/invalid session must still be able to clear its cookie.
        return app
            .MapPost(Tag.ToLower() + "/logout", (Delegate)HandleAsync)
            .AllowAnonymous()
            .WithTags(Tag);
    }

    private async Task<Ok> HandleAsync(HttpContext httpContext)
    {
        await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        return TypedResults.Ok();
    }
}
