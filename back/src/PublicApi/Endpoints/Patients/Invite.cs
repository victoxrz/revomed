using System.Buffers.Text;
using System.Text;
using Domain.Enums;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Patients;

public class Invite : BaseEndpoint
{
    public record InviteResponse(string AcceptanceLink);

    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app) =>
        app.MapPost(Tag.ToLower() + "/{id}/invite", HandleAsync).RequireRoles(UserRole.Assistant);

    private async Task<Results<ProblemHttpResult, Ok<InviteResponse>>> HandleAsync(
        [FromRoute] int id,
        UserManager<Account> userManager,
        IConfiguration config
    )
    {
        var account = await userManager.FindByIdAsync(id.ToString());
        if (account is null)
            return Problems.NotFound();

        if (account.Role != UserRole.Patient)
            return Problems.BadRequest("The account is not a patient.");

        var invitation = await userManager.GenerateInvitationTokenAsync(account);
        if (!invitation.IsSuccessful)
            return Problems.BadRequest(invitation.Error);

        var encoded = Base64Url.EncodeToString(Encoding.UTF8.GetBytes(invitation.Data));

        return TypedResults.Ok(
            new InviteResponse(
                InvitationExtensions
                    .GetAcceptanceLink(config["FrontendBaseUrl"]!, account.Id, encoded)
                    .ToString()
            )
        );
    }
}
