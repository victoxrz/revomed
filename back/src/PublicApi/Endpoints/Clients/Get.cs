using AppCore.Interfaces.Services;
using Domain.Enums;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Clients;

public class Get : BaseEndpoint
{
    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app) =>
        app.MapGet(Tag.ToLower() + "/{id:int}", HandleAsync).RequireRoles(UserRole.Assistant);

    private async Task<Results<ProblemHttpResult, Ok<ClientDetailsResponse>>> HandleAsync(
        [FromRoute] int id,
        IAccountService accountService,
        CancellationToken ct
    )
    {
        var result = await accountService.GetClientByIdAsync(id, ct);

        return result switch
        {
            ClientDetailsResponse client => TypedResults.Ok(client),
            string error => Problems.NotFound(error),
        };
    }
}
