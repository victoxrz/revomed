using System.Text;
using Azure.Core;
using Domain.Enums;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Accounts;

public class InviteInfo : BaseEndpoint
{
    public record InviteInfoRequest(int UserId, string Token);

    public record InviteInfoResponse(string Email, string[] Methods);

    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app) =>
        app.MapPost(Tag.ToLower() + "/invite-info", HandleAsync).AllowAnonymous();

    private async Task<Results<Ok<InviteInfoResponse>, ProblemHttpResult>> HandleAsync(
        [FromBody] InviteInfoRequest request,
        UserManager<Account> userManager
    )
    {
        var invalid = Problems.BadRequest("Invalid or expired invitation.");

        if (!InvitationExtensions.TryDecodeToken(request.Token, out var token))
            return invalid;

        var account = await userManager.FindByIdAsync(request.UserId.ToString());
        if (account is null || account.Status != AccountStatus.Invited)
            return invalid;

        if (!await userManager.VerifyInvitationTokenAsync(account, token))
            return invalid;

        string[] methods = account.Role == UserRole.Patient ? ["password", "google"] : ["password"];

        return TypedResults.Ok(new InviteInfoResponse(account.Email ?? string.Empty, methods));
    }
}
