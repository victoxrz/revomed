using System.Security.Claims;
using Domain.Entities.Users;
using Domain.Enums;
using Infrastructure.Data;
using Infrastructure.Identity;
using Mapster;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Accounts;

public class Profile : BaseEndpoint
{
    public record GetUserResponse
    {
        public int Id { get; init; }
        public required string FirstName { get; init; }
        public required string LastName { get; init; }
        public string? Patronymic { get; init; }
        public required string Email { get; init; }
        public string? PhoneNumber { get; init; }
        public UserRole UserRole { get; init; }
    };

    public record GetMedicResponse : GetUserResponse
    {
        public required string Specialty { get; init; }
    }

    public record GetPatientResponse : GetUserResponse
    {
        public DateOnly Birthday { get; init; }
        public Gender Gender { get; init; }
        public BloodType BloodType { get; init; }
        public required string Idnp { get; init; }
        public required string Job { get; init; }
        public required string StreetAddress { get; init; }
        public required string Country { get; init; }
        public required string InsurancePolicy { get; init; }
        public bool? IsInsure { get; init; }
    }

    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app)
    {
        return app.MapGet(Tag.ToLower() + "/profile", HandleAsync);
    }

    private async Task<Results<ProblemHttpResult, Ok<GetUserResponse>>> HandleAsync(
        ClaimsPrincipal claims,
        UserManager<Account> userManager,
        PostgresDbContext db,
        CancellationToken ct
    )
    {
        if (
            !int.TryParse(claims.FindFirstValue(ClaimTypes.NameIdentifier), out var accountId)
            || claims.FindFirstValue(ClaimTypes.Email) is not string email
            || claims.FindFirstValue(ClaimTypes.MobilePhone) is not string phone
            || !Enum.TryParse<UserRole>(claims.FindFirstValue(ClaimTypes.Role), out var role)
        )
            return Problems.BadRequest("Try to log in again");

        var profile = await db
            .Profiles.AsNoTracking()
            .SingleOrDefaultAsync(x => x.AccountId == accountId, ct);

        if (profile is null)
            return Problems.NotFound();

        GetUserResponse? response = (role, profile) switch
        {
            (UserRole.Admin or UserRole.Assistant, _) => profile.Adapt<GetUserResponse>(),
            (UserRole.Medic, Medic m) => m.Adapt<GetMedicResponse>(),
            (UserRole.Patient, Patient p) => p.Adapt<GetPatientResponse>(),
            _ => null,
        };

        if (response is null)
            return Problems.BadRequest("Try to log in again");

        return TypedResults.Ok(
            response with
            {
                Id = accountId,
                Email = email,
                PhoneNumber = phone,
                UserRole = role,
            }
        );
    }
}
