using AppCore.Interfaces.Repository;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PublicApi.Authentication;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Accounts;

public class GoogleAuth : BaseEndpoint
{
    public record GoogleAuthRequest(string IdToken);

    public record GoogleAuthResponse(int UserId, string Email, string UserRole);

    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app)
    {
        return app.MapPost(Tag.ToLower() + "/google-auth", HandleAsync).AllowAnonymous().WithTags(Tag);
    }

    private async Task<Results<BadRequest<ErrorResponse>, Ok<GoogleAuthResponse>>> HandleAsync(
        [FromBody] GoogleAuthRequest request,
        HttpContext httpContext,
        IUserRepository repo,
        IConfiguration config,
        CancellationToken ct = default
    )
    {
        try
        {
            // 1. Validate Google ID Token
            var clientId = config["Authentication:Google:ClientId"];

            var payload = await GoogleJsonWebSignature.ValidateAsync(
                request.IdToken,
                new GoogleJsonWebSignature.ValidationSettings { Audience = [clientId] }
            );

            // 2. Extract user info from payload
            if (!payload.EmailVerified)
                return TypedResults.BadRequest(new ErrorResponse("Email not verified"));

            // 3. Find User
            var user = await repo.FindByEmail(payload.Email).SingleOrDefaultAsync(ct);
            if (user == null)
                return TypedResults.BadRequest(new ErrorResponse("User not found. Please sign up first."));

            // 4. Create session
            await httpContext.SignInUserAsync(user);

            return TypedResults.Ok(new GoogleAuthResponse(user.Id, user.Email, user.UserRole.ToString()));
        }
        catch (InvalidJwtException)
        {
            return TypedResults.BadRequest(new ErrorResponse("Invalid Google token"));
        }
    }
}
