using AppCore.Interfaces.Services;
using Domain.Enums;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Patients;

public class ListLinks : BaseEndpoint
{
    public record ListLinksRequest([FromQuery] bool IncludeEnded = false);

    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app) =>
        app.MapGet(Tag.ToLower() + "/{patientId:int}/links", HandleAsync)
            .RequireRoles(UserRole.Assistant);

    private async Task<Results<ProblemHttpResult, Ok<PatientLinkListResponse>>> HandleAsync(
        [FromRoute] int patientId,
        [AsParameters] ListLinksRequest request,
        IPatientLinkService linkService,
        CancellationToken ct
    )
    {
        var result = await linkService.ListLinksAsync(patientId, request.IncludeEnded, ct);

        return result switch
        {
            PatientLinkListResponse links => TypedResults.Ok(links),
            string error => Problems.NotFound(error),
        };
    }
}
