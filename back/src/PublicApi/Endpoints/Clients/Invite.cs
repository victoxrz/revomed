using AppCore.Interfaces.Services;
using Domain.Enums;
using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Clients;

public class Invite : BaseEndpoint
{
    public record InviteRequest(string Email);

    public class InviteRequestValidator : AbstractValidator<InviteRequest>
    {
        public InviteRequestValidator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        }
    }

    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app) =>
        app.MapPost(Tag.ToLower() + "/invite", HandleAsync)
            .WithValidation<InviteRequest>()
            .RequireRoles(UserRole.Assistant);

    private async Task<Results<ProblemHttpResult, Ok<ClientInviteResponse>>> HandleAsync(
        [FromBody] InviteRequest request,
        IAccountService accountService,
        CancellationToken ct
    )
    {
        var result = await accountService.InviteClientAsync(request.Email, ct);

        return result switch
        {
            ClientInviteResponse invite => TypedResults.Ok(invite),
            string error => error switch
            {
                "staffAccount" or "clientAlreadyActive" or "clientSuspended" or "emailAlreadyRegistered" =>
                    Problems.Conflict(error),
                _ => Problems.BadRequest(error),
            },
        };
    }
}
