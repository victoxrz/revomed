using Domain.Enums;
using Infrastructure.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Patients;

public class List : BaseEndpoint
{
    public record ListItem(int Id, string FirstName, string LastName, string IdnpSuffix);

    public record ListResponse(IEnumerable<ListItem> Patients, int TotalCount);

    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app) =>
        app.MapGet(Tag.ToLower(), HandleAsync).RequireRoles(UserRole.Medic, UserRole.Admin);

    private async Task<Results<ProblemHttpResult, Ok<ListResponse>>> HandleAsync(
        [FromQuery] int Page,
        [FromQuery] int PageSize,
        PostgresDbContext db,
        CancellationToken ct
    )
    {
        var patients = db.Patients.OrderBy(p => p.AccountId);

        var totalCount = await patients.CountAsync(ct);
        if (totalCount == 0)
            return Problems.NotFound();

        if (Page < 1)
            Page = 1;
        if (PageSize < 1)
            PageSize = 20;

        var items = await patients
            .Skip((Page - 1) * PageSize)
            .Take(PageSize)
            .Select(p => new ListItem(
                p.AccountId,
                p.FirstName,
                p.LastName,
                p.Idnp.Substring(p.Idnp.Length - 4)
            ))
            .ToListAsync(ct);

        return TypedResults.Ok(new ListResponse(items, totalCount));
    }
}
