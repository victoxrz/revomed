using AppCore.Interfaces.Services;
using Domain.Enums;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Users;

public class Suspend : BaseEndpoint
{
    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app) =>
        app.MapPost(Tag.ToLower() + "/{id}/suspend", HandleAsync)
            .RequireAuthorization()
            .RequireRoles(UserRole.Admin);

    private async Task<Results<ProblemHttpResult, Ok>> HandleAsync(
        [FromRoute] int id,
        IAccountService accountService,
        CancellationToken ct
    )
    {
        var result = await accountService.SetStaffStatusAsync(id, AccountStatus.Suspended, ct);

        return result switch
        {
            string error => Problems.NotFound(error),
            _ => TypedResults.Ok(),
        };
    }
}
