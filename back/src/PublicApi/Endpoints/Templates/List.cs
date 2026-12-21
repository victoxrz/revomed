using AppCore.Interfaces.Repository;
using Mapster;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Templates;

public class List : BaseEndpoint
{
    public record ListItem(int Id, string Name);

    public record ListResponse(IEnumerable<ListItem> Templates, int TotalCount);

    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app)
    {
        return app.MapGet(Tag.ToLower(), HandleAsync)
            .RequireAuthorization()
            .RequireRoles(Domain.Enums.UserRole.Admin, Domain.Enums.UserRole.Medic)
            .WithTags(Tag);
    }

    private Results<Ok<ListResponse>, ProblemHttpResult> HandleAsync(
        [FromQuery] int page,
        [FromQuery] int pageSize,
        IVisitTemplateRepository repo
    )
    {
        var templates = repo.GetAll();
        if (!templates.Any())
            return Problems.NotFound();

        var response = new ListResponse(
            templates
                .OrderBy(p => p.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => p.Adapt<ListItem>()),
            templates.Count()
        );

        return TypedResults.Ok(response);
    }
}
