using AppCore.Interfaces;
using AppCore.Interfaces.Services;
using Domain.Enums;
using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Clients;

public class List : BaseEndpoint
{
    public record ListRequest([FromQuery] int Page, [FromQuery] int PageSize);

    public class ListRequestValidator : AbstractValidator<ListRequest>
    {
        public ListRequestValidator()
        {
            RuleFor(x => x.Page).InclusiveBetween(1, 100_000);
            RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        }
    }

    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app) =>
        app.MapGet(Tag.ToLower(), HandleAsync).WithValidation<ListRequest>().RequireRoles(UserRole.Assistant);

    private async Task<Ok<PagedResult<ClientListItem>>> HandleAsync(
        [AsParameters] ListRequest request,
        IAccountService accountService,
        CancellationToken ct
    )
    {
        var result = await accountService.GetClientsAsync(request.Page, request.PageSize, ct);
        return TypedResults.Ok(result);
    }
}
