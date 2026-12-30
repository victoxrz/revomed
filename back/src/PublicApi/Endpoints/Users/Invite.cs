using AppCore.Interfaces.Services;
using Domain.Enums;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Users;

public class Invite : BaseEndpoint
{
    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app) =>
        app.MapPost(Tag.ToLower() + "/{id}/invite", HandleAsync).RequireRoles(UserRole.Admin);

    private async Task<Results<ProblemHttpResult, Ok<InviteLinkResponse>>> HandleAsync(
        [FromRoute] int id,
        IAccountService accountService,
        CancellationToken ct
    )
    {
        var result = await accountService.InviteStaffAsync(id, ct);

        return result switch
        {
            InviteLinkResponse invite => TypedResults.Ok(invite),
            string error => error == "staffNotFound" ? Problems.NotFound(error) : Problems.BadRequest(error),
        };
    }
}
