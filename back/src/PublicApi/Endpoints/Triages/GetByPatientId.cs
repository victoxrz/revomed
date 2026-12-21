using AppCore.Interfaces.Repository;
using Mapster;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Triages;

public class GetByPatientId : BaseEndpoint
{
    public record GetResponse(
        float Temperature,
        int SystolicPressure,
        int DiastolicPressure,
        int HeartRate,
        int RespiratoryRate,
        float Weight,
        int Height,
        float WaistCircumference,
        DateTime UpdatedAt
    );

    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app)
    {
        return app.MapGet(Tag.ToLower() + "/patients/{patientId}/latest", HandleAsync)
            .RequireAuthorization()
            .RequireRoles(Domain.Enums.UserRole.Medic, Domain.Enums.UserRole.Assistant)
            .WithTags(Tag);
    }

    private async Task<Results<ProblemHttpResult, Ok<GetResponse>>> HandleAsync(
        [FromRoute] int patientId,
        ITriageRepository repo,
        CancellationToken ct
    )
    {
        var response = await repo.GetByPatientId(patientId, ct);
        if (response == null)
            return Problems.NotFound();

        return TypedResults.Ok(response.Adapt<GetResponse>());
    }
}
