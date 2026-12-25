using Domain.Enums;
using FluentValidation;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Accounts;

public class AcceptInvite : BaseEndpoint
{
    public record AcceptInvitationRequest(int UserId, string Token, string Password, string ConfirmPassword);

    public class AcceptInvitationRequestValidator : AbstractValidator<AcceptInvitationRequest>
    {
        public AcceptInvitationRequestValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.Token).NotEmpty();
            RuleFor(x => x.Password).NotEmpty().MaximumLength(100);
            RuleFor(x => x.ConfirmPassword).Equal(x => x.Password);
        }
    }

    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app) =>
        app.MapPost(Tag.ToLower() + "/accept-invite", HandleAsync)
            .WithValidation<AcceptInvitationRequest>()
            .AllowAnonymous();

    private async Task<Results<Ok, ProblemHttpResult, ValidationProblem>> HandleAsync(
        [FromBody] AcceptInvitationRequest request,
        UserManager<Account> userManager
    )
    {
        var invalid = Problems.BadRequest("invalidInvite", "Invalid or expired invitation.");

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
            return TypedResults.ValidationProblem(
                result
                    .Errors.GroupBy(e => e.Code)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.Description).ToArray()),
                extensions: new Dictionary<string, object?> { ["messageKey"] = "invalidPassword" }
            );

        return TypedResults.Ok();
    }
}
