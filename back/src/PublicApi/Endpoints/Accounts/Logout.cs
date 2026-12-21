using Infrastructure.Identity;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Accounts;

public class Logout : BaseEndpoint
{
    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app)
    {
        // Allow anonymous: an expired/invalid session must still be able to clear its cookie.
        return app.MapPost(Tag.ToLower() + "/logout", HandleAsync).AllowAnonymous();
    }

    private async Task<Ok> HandleAsync(SignInManager<Account> signInManager)
    {
        await signInManager.SignOutAsync();
        return TypedResults.Ok();
    }
}
