using Domain.Enums;
using FluentValidation;
using Infrastructure.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Users;

public class List : BaseEndpoint
{
    public record ListRequest([FromQuery] int Page, [FromQuery] int PageSize);

    public record ListItem(
        int Id,
        string Email,
        string? PhoneNumber,
        UserRole UserRole,
        AccountStatus Status
    );

    public record ListResponse(IEnumerable<ListItem> Users, int TotalCount);

    public class ListRequestValidator : AbstractValidator<ListRequest>
    {
        public ListRequestValidator()
        {
            RuleFor(x => x.Page).InclusiveBetween(1, 100_000);
            RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        }
    }

    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app) =>
        app.MapGet(Tag.ToLower(), HandleAsync).RequireRoles(UserRole.Admin);

    private async Task<Ok<ListResponse>> HandleAsync(
        [AsParameters] ListRequest request,
        PostgresDbContext db,
        CancellationToken ct
    )
    {
        var query = db.Users.Where(a => a.Role.IsStaff());
        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderBy(a => a.Id)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(a => new ListItem(a.Id, a.Email ?? "", a.PhoneNumber, a.Role, a.Status))
            .ToListAsync(ct);

        return TypedResults.Ok(new ListResponse(items, totalCount));
    }
}
