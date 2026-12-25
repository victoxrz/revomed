using Domain.Enums;
using Infrastructure.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Patients;

public class Get : BaseEndpoint
{
    public record GetResponse(
        int Id,
        string Email,
        AccountStatus Status,
        string LastName,
        string FirstName,
        string? Patronymic,
        DateOnly Birthday,
        Gender Gender,
        string Idnp,
        string Job,
        string Phone,
        string StreetAddress,
        string Country,
        BloodType BloodType,
        string? InsurancePolicy,
        bool? IsInsured
    );

    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app) =>
        app.MapGet(Tag.ToLower() + "/{id:int}", HandleAsync).RequireRoles(UserRole.Medic, UserRole.Assistant);

    public async Task<Results<ProblemHttpResult, Ok<GetResponse>>> HandleAsync(
        [FromRoute] int id,
        PostgresDbContext db,
        CancellationToken ct = default
    )
    {
        var response = await db
            .Patients.Where(p => p.AccountId == id)
            .Join(
                db.Users,
                patient => patient.AccountId,
                account => account.Id,
                (patient, account) =>
                    new GetResponse(
                        patient.AccountId,
                        account.Email ?? string.Empty,
                        account.Status,
                        patient.LastName,
                        patient.FirstName,
                        patient.Patronymic,
                        patient.Birthday,
                        patient.Gender,
                        patient.Idnp,
                        patient.Job,
                        account.PhoneNumber ?? string.Empty,
                        patient.StreetAddress,
                        patient.Country,
                        patient.BloodType,
                        patient.InsurancePolicy,
                        patient.IsInsured
                    )
            )
            .SingleOrDefaultAsync(ct);

        return response is null ? Problems.NotFound("patientNotFound") : TypedResults.Ok(response);
    }
}
