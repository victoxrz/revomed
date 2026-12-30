using AppCore.Interfaces.Services;
using Domain.Enums;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Users;

public class Get : BaseEndpoint
{
    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app) =>
        app.MapGet(Tag.ToLower() + "/{id}", HandleAsync).RequireRoles(UserRole.Admin);

    public async Task<Results<ProblemHttpResult, Ok<StaffDetailsResponse>>> HandleAsync(
        [FromRoute] int id,
        IAccountService accountService,
        CancellationToken ct = default
    )
    {
        var result = await accountService.GetStaffByIdAsync(id, ct);

        return result switch
        {
            StaffDetailsResponse details => TypedResults.Ok(details),
            string error => Problems.NotFound(error),
        };
    }
}
