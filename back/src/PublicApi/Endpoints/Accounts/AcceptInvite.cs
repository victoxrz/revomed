using System.Buffers.Text;
using System.Text;
using Domain.Enums;
using FluentValidation;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Accounts;

public class AcceptInvite : BaseEndpoint
{
    public record AcceptInvitationRequest(int UserId, string Token, string Password);

    public class AcceptInvitationRequestValidator : AbstractValidator<AcceptInvitationRequest>
    {
        public AcceptInvitationRequestValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.Token).NotEmpty();
            RuleFor(x => x.Password).NotEmpty().MinimumLength(8);
        }
    }

    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app) =>
        app.MapPost(Tag.ToLower() + "/accept-invite", HandleAsync)
            .WithValidation<AcceptInvitationRequest>()
            .AllowAnonymous();

    private async Task<Results<Ok, ProblemHttpResult>> HandleAsync(
        [FromBody] AcceptInvitationRequest request,
        UserManager<Account> userManager
    )
    {
        var invalid = Problems.BadRequest("Invalid or expired invitation.");

        var account = await userManager.FindByIdAsync(request.UserId.ToString());
        if (account is null || account.Status != AccountStatus.Invited)
            return invalid;

        if (!InvitationExtensions.TryDecodeToken(request.Token, out var token))
            return invalid;

        if (!await userManager.VerifyInvitationTokenAsync(account, token))
            return invalid;

        // AddPasswordAsync validates the password and, only on success, persists
        // all tracked changes (including activation) in one update.
        account.Activate();

        var result = await userManager.AddPasswordAsync(account, request.Password);
        if (!result.Succeeded)
            return Problems.BadRequest(
                string.Join(" ", result.Errors.Select(e => e.Description))
            );

        return TypedResults.Ok();
    }
}
