using Domain.Enums;
using Google.Apis.Auth;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Accounts;

public class LoginGoogle : BaseEndpoint
{
    private const string GoogleProvider = "Google";

    public record LoginGoogleRequest(string IdToken);

    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app) =>
        app.MapPost(Tag.ToLower() + "/login-google", HandleAsync).AllowAnonymous();

    private async Task<Results<ProblemHttpResult, Ok>> HandleAsync(
        [FromBody] LoginGoogleRequest request,
        UserManager<Account> userManager,
        SignInManager<Account> signInManager,
        IConfiguration config
    )
    {
        GoogleJsonWebSignature.Payload payload;
        try
        {
            payload = await GoogleJsonWebSignature.ValidateAsync(
                request.IdToken,
                new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = [config["Authentication:Google:ClientId"]!],
                }
            );
        }
        catch (InvalidJwtException)
        {
            return Problems.Unauthorized("Invalid Google token.");
        }

        var account = await userManager.FindByLoginAsync(GoogleProvider, payload.Subject);

        if (account is null || account.Role != UserRole.Patient)
            return Problems.Unauthorized("No patient account is linked to this Google account.");

        var result = await signInManager.ExternalLoginSignInAsync(
            GoogleProvider,
            payload.Subject,
            isPersistent: false
        );

        if (result.RequiresTwoFactor) { }

        return result.Succeeded
            ? TypedResults.Ok()
            : Problems.Unauthorized("Google sign-in failed.");
    }
}
