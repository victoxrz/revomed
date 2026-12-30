using System.Security.Claims;
using AppCore.Interfaces.Repository;
using Domain.Entities.Visits;
using Domain.Enums;
using Infrastructure.Data;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Visits;

public class GetByPatientId : BaseEndpoint
{
    public record MedicData(string FirstName, string LastName, string Specialty);

    public record TriageData(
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

    public record GetResponse(
        int Id,
        DateTime CreatedAt,
        List<List<string>> Titles,
        Dictionary<string, string> Fields,
        MedicData Medic,
        TriageData? Triage = null
    );

    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app)
    {
        TypeAdapterConfig<Visit, GetResponse>
            .NewConfig()
            .Map(d => d.Titles, s => s.Template.Titles)
            .Map(d => d.Triage, s => s.Triage.Adapt<TriageData>() ?? null)
            .Compile();

        return app.MapGet(Tag.ToLower() + "/get", HandleAsync)
            .RequireAuthorization()
            .RequireRoles(UserRole.Medic, UserRole.Client)
            .Produces<List<GetResponse>>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .WithTags(Tag);
    }

    /// <summary>
    /// Get visits by <paramref name="patientId"/>, only medics and the patient himself can access this endpoint
    /// </summary>
    /// <param name="patientId"></param>
    /// <param name="visitRepo"></param>
    /// <param name="userRepo"></param>
    /// <param name="claims"></param>
    /// <returns></returns>
    private async Task<IResult> HandleAsync(
        [FromQuery] int patientId,
        IVisitRepository visitRepo,
        PostgresDbContext db,
        ClaimsPrincipal claims,
        CancellationToken ct
    )
    {
        var (_, error) = await claims.AuthorizePatientAccessAsync(patientId, db, ct);
        if (error is not null)
            return error;

        var response = visitRepo.GetByPatientId(patientId);
        if (!response.Any())
            return Problems.BadRequest("No visits found for this patient.");

        return TypedResults.Ok(
            response.OrderByDescending(e => e.CreatedAt).ProjectToType<GetResponse>().ToList()
        );
    }
}
