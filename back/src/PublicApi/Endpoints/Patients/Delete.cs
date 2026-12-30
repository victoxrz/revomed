using Domain.Enums;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Patients;

public class Delete : BaseEndpoint
{
    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app) =>
        app.MapDelete(Tag.ToLower() + "/{id}", HandleAsync).RequireRoles(UserRole.Admin);

    // Accounts and patients are never hard-deleted. Removing a patient keeps the clinical
    // record for history.
    // TODO: need to rethink this endpoint
    public Task<Ok> HandleAsync([FromRoute] int id) => Task.FromResult(TypedResults.Ok());
}
