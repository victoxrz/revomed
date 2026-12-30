using System.Security.Claims;
using Domain.Entities.Users;
using Domain.Enums;
using Infrastructure.Data;
using Mapster;
using Microsoft.AspNetCore.Http.HttpResults;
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
        public required string Email { get; init; }
        public string? PhoneNumber { get; init; }
        public UserRole UserRole { get; init; }
    };

    public record GetMedicResponse : GetUserResponse
    {
        public required string Specialty { get; init; }
    }

    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app)
    {
        return app.MapGet(Tag.ToLower() + "/profile", HandleAsync);
    }

    private async Task<Results<ProblemHttpResult, Ok<GetUserResponse>>> HandleAsync(
        ClaimsPrincipal claims,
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

        // TODO: Client self-profile is intentionally excluded. Patient data should be loaded
        // through the patient endpoint, with linked account access on a separate page/tab.
        if (role == UserRole.Client)
            return Problems.Forbidden();

        var profile = await db
            .StaffProfiles.AsNoTracking()
            .SingleOrDefaultAsync(x => x.AccountId == accountId, ct);

        if (profile is null)
            return Problems.NotFound();

        GetUserResponse? response = (role, profile) switch
        {
            (UserRole.Medic, Medic m) => m.Adapt<GetMedicResponse>(),
            (UserRole.Admin or UserRole.Assistant, _) => profile.Adapt<GetUserResponse>(),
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
