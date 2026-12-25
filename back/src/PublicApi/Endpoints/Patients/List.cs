using Domain.Enums;
using FluentValidation;
using Infrastructure.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Patients;

public class List : BaseEndpoint
{
    public record ListItem(int Id, string FirstName, string LastName, string IdnpSuffix);

    public record ListRequest([FromQuery] int Page, [FromQuery] int PageSize);

    public record ListResponse(IEnumerable<ListItem> Patients, int TotalCount);

    public class ListRequestValidator : AbstractValidator<ListRequest>
    {
        public ListRequestValidator()
        {
            RuleFor(x => x.Page).InclusiveBetween(1, 100_000);
            RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        }
    }

    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app) =>
        app.MapGet(Tag.ToLower(), HandleAsync)
            .WithValidation<ListRequest>()
            .RequireRoles(UserRole.Medic, UserRole.Admin);

    private async Task<Ok<ListResponse>> HandleAsync(
        [AsParameters] ListRequest request,
        PostgresDbContext db,
        CancellationToken ct
    )
    {
        var totalCount = await db.Patients.CountAsync(ct);

        var items = await db
            .Patients.OrderBy(p => p.AccountId)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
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
