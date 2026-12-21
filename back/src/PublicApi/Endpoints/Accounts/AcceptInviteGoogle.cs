using System.Text;
using Domain.Enums;
using FluentValidation;
using Google.Apis.Auth;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Accounts;

public class AcceptInviteGoogle : BaseEndpoint
{
    private const string GoogleProvider = "Google";

    public record AcceptInvitationGoogleRequest(int UserId, string Token, string IdToken);

    public class AcceptInvitationGoogleRequestValidator : AbstractValidator<AcceptInvitationGoogleRequest>
    {
        public AcceptInvitationGoogleRequestValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.Token).NotEmpty();
            RuleFor(x => x.IdToken).NotEmpty();
        }
    }

    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app) =>
        app.MapPost(Tag.ToLower() + "/accept-invite-google", HandleAsync)
            .WithValidation<AcceptInvitationGoogleRequest>()
            .AllowAnonymous();

    private async Task<Results<Ok, ProblemHttpResult>> HandleAsync(
        [FromBody] AcceptInvitationGoogleRequest request,
        UserManager<Account> userManager,
        SignInManager<Account> signInManager,
        IConfiguration config
    )
    {
        var invalid = Problems.BadRequest("Invalid or expired invitation.");

        var account = await userManager.FindByIdAsync(request.UserId.ToString());
        if (account is null || account.Status != AccountStatus.Invited || account.Role != UserRole.Patient)
            return invalid;

        if (!InvitationExtensions.TryDecodeToken(request.Token, out var token))
            return invalid;

        if (!await userManager.VerifyInvitationTokenAsync(account, token))
            return invalid;

        var payload = await ValidateGoogleTokenAsync(
            request.IdToken,
            config["Authentication:Google:ClientId"]!
        );
        if (payload is not { EmailVerified: true })
            return Problems.Unauthorized("The Google account could not be verified.");

        if (!string.Equals(account.Email, payload.Email, StringComparison.OrdinalIgnoreCase))
            return Problems.BadRequest(
                "The Google account does not match the invited email address."
            );

        // AddLoginAsync validates the provider and, only on success, persists
        // all tracked changes (including activation) in one update.
        account.Activate();

        var result = await userManager.AddLoginAsync(
            account,
            new UserLoginInfo(GoogleProvider, payload.Subject, GoogleProvider)
        );
        if (!result.Succeeded)
            return Problems.BadRequest("Could not link the Google account.");

        await userManager.UpdateSecurityStampAsync(account);
        await signInManager.SignInAsync(account, isPersistent: false);
        return TypedResults.Ok();
    }

    private static async Task<GoogleJsonWebSignature.Payload?> ValidateGoogleTokenAsync(
        string idToken,
        string clientId
    )
    {
        try
        {
            return await GoogleJsonWebSignature.ValidateAsync(
                idToken,
                new GoogleJsonWebSignature.ValidationSettings { Audience = [clientId] }
            );
        }
        catch (InvalidJwtException)
        {
            return null;
        }
    }
}
