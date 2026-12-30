using AppCore.Interfaces.Services;
using Domain.Enums;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Patients;

public class RevokeLink : BaseEndpoint
{
    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app) =>
        app.MapDelete(Tag.ToLower() + "/{patientId:int}/links/{accountId:int}", HandleAsync)
            .RequireRoles(UserRole.Assistant);

    private async Task<Results<ProblemHttpResult, NoContent>> HandleAsync(
        [FromRoute] int patientId,
        [FromRoute] int accountId,
        IPatientLinkService linkService,
        CancellationToken ct
    )
    {
        var result = await linkService.RevokeLinkAsync(patientId, accountId, ct);

        return result switch
        {
            string error => Problems.NotFound(error),
            _ => TypedResults.NoContent(),
        };
    }
}
