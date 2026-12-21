using Domain.Entities.Users;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Users;

public class Get : BaseEndpoint
{
    public record GetResponse(
        int Id,
        string Email,
        string FirstName,
        string LastName,
        string? Patronymic,
        string? Phone,
        UserRole Role,
        AccountStatus Status,
        string? Specialty
    );

    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app) =>
        app.MapGet(Tag.ToLower() + "/{id}", HandleAsync).RequireRoles(UserRole.Admin);

    public async Task<Results<ProblemHttpResult, Ok<GetResponse>>> HandleAsync(
        [FromRoute] int id,
        PostgresDbContext db,
        CancellationToken ct = default
    )
    {
        var row = await db
            .Users.Where(account => account.Id == id && account.Role != UserRole.Patient)
            .Join(
                db.Profiles,
                account => account.Id,
                profile => profile.AccountId,
                (account, profile) => new { Account = account, Profile = profile }
            )
            .SingleOrDefaultAsync(ct);

        if (row is null)
            return Problems.NotFound();

        return TypedResults.Ok(
            new GetResponse(
                row.Account.Id,
                row.Account.Email ?? string.Empty,
                row.Profile.FirstName,
                row.Profile.LastName,
                row.Profile.Patronymic,
                row.Account.PhoneNumber,
                row.Account.Role,
                row.Account.Status,
                row.Profile is Medic medic ? medic.Specialty : null
            )
        );
    }
}
