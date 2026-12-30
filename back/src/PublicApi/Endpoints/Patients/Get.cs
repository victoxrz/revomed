using AppCore.Interfaces.Repository;
using Domain.Enums;
using Mapster;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Patients;

public class Get : BaseEndpoint
{
    // TODO: Linked portal account access (email, status, relationship) should be returned
    // by a separate endpoint and displayed on a dedicated tab of the patient page.
    public record GetResponse(
        int Id,
        string FirstName,
        string LastName,
        DateOnly Birthday,
        Gender Gender,
        string ContactPhone,
        string? ContactEmail,
        string? Idnp,
        BloodType? BloodType,
        string? StreetAddress,
        string? Country,
        string? InsurancePolicy,
        bool? IsInsured
    );

    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app) =>
        app.MapGet(Tag.ToLower() + "/{id:int}", HandleAsync).RequireRoles(UserRole.Medic, UserRole.Assistant);

    public async Task<Results<ProblemHttpResult, Ok<GetResponse>>> HandleAsync(
        [FromRoute] int id,
        IPatientRepository repo,
        CancellationToken ct = default
    )
    {
        var patient = await repo.GetByIdAsync(id, ct);
        if (patient is null)
            return Problems.NotFound("patientNotFound");

        return TypedResults.Ok(patient.Adapt<GetResponse>());
    }
}
