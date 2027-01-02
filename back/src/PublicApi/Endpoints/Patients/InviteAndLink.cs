using AppCore.Interfaces.Repository;
using AppCore.Interfaces.Services;
using Domain.Enums;
using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Patients;

public class InviteAndLink : BaseEndpoint
{
    public record InviteAndLinkRequest(
        string Email,
        PatientRelationship Relationship = PatientRelationship.Self
    );

    public class InviteAndLinkRequestValidator : AbstractValidator<InviteAndLinkRequest>
    {
        public InviteAndLinkRequestValidator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
            RuleFor(x => x.Relationship).IsInEnum();
        }
    }

    public record InviteAndLinkResponse(
        int AccountId,
        int PatientId,
        PatientRelationship Relationship,
        DateTime LinkedAt,
        string AcceptanceLink
    );

    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app) =>
        app.MapPost(Tag.ToLower() + "/{patientId:int}/links/invite", HandleAsync)
            .WithAutoValidation()
            .RequireRoles(UserRole.Assistant);

    private async Task<Results<ProblemHttpResult, Created<InviteAndLinkResponse>>> HandleAsync(
        [FromRoute] int patientId,
        [FromBody] InviteAndLinkRequest request,
        IPatientRepository patientRepo,
        IAccountService accountService,
        IPatientLinkService linkService,
        CancellationToken ct
    )
    {
        var patient = await patientRepo.GetByIdAsync(patientId, ct);
        if (patient is null)
            return Problems.NotFound("patientNotFound");

        var invite = await accountService.InviteClientAsync(request.Email, ct);

        return invite switch
        {
            string error => error switch
            {
                "staffAccount" or "clientAlreadyActive" or "clientSuspended" or "emailAlreadyRegistered" =>
                    Problems.Conflict(error),
                _ => Problems.BadRequest(error),
            },
            ClientInviteResponse inviteResponse => await CreateLinkAsync(
                patientId,
                request,
                inviteResponse,
                linkService,
                ct
            ),
        };
    }

    private static async Task<Results<ProblemHttpResult, Created<InviteAndLinkResponse>>> CreateLinkAsync(
        int patientId,
        InviteAndLinkRequest request,
        ClientInviteResponse invite,
        IPatientLinkService linkService,
        CancellationToken ct
    )
    {
        var result = await linkService.CreateLinkAsync(patientId, request.Email, request.Relationship, ct);

        return result switch
        {
            PatientLinkResponse link => TypedResults.Created(
                $"/api/patients/{patientId}/links",
                new InviteAndLinkResponse(
                    link.AccountId,
                    patientId,
                    link.Relationship,
                    link.LinkedAt,
                    invite.AcceptanceLink
                )
            ),
            string error => error switch
            {
                "patientNotFound" or "clientNotFound" => Problems.NotFound(error),
                "staffAccountNotAllowed"
                or "clientSuspended"
                or "selfLinkAlreadyExists"
                or "linkAlreadyExists" => Problems.Conflict(error),
                _ => Problems.BadRequest(error),
            },
        };
    }
}
