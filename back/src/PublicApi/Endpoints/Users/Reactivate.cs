using Domain.Enums;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Users;

public class Reactivate : BaseEndpoint
{
    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app) =>
        app.MapPost(Tag.ToLower() + "/{id}/reactivate", HandleAsync)
            .RequireAuthorization()
            .RequireRoles(UserRole.Admin);

    private async Task<Results<ProblemHttpResult, Ok>> HandleAsync(
        [FromRoute] int id,
        IAccountService accountService,
        UserManager<Account> userManager
    )
    {
        var account = await userManager.FindByIdAsync(id.ToString());
        if (account is null)
            return Problems.NotFound();

        await accountService.SetStatusAsync(account, AccountStatus.Active);

        return TypedResults.Ok();
    }
}
