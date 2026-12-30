using AppCore.Interfaces.Services;
using Domain.Enums;
using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Patients;

public class CreateLink : BaseEndpoint
{
    public record CreateLinkRequest(
        string Email,
        PatientRelationship Relationship = PatientRelationship.Self
    );

    public class CreateLinkRequestValidator : AbstractValidator<CreateLinkRequest>
    {
        public CreateLinkRequestValidator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
            RuleFor(x => x.Relationship).IsInEnum();
        }
    }

    public record CreateLinkResponse(
        int AccountId,
        int PatientId,
        PatientRelationship Relationship,
        DateTime LinkedAt
    );

    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app) =>
        app.MapPost(Tag.ToLower() + "/{patientId:int}/links", HandleAsync)
            .WithValidation<CreateLinkRequest>()
            .RequireRoles(UserRole.Assistant);

    private async Task<Results<ProblemHttpResult, Created<CreateLinkResponse>>> HandleAsync(
        [FromBody] CreateLinkRequest request,
        [FromRoute] int patientId,
        IPatientLinkService linkService,
        CancellationToken ct
    )
    {
        var result = await linkService.CreateLinkAsync(patientId, request.Email, request.Relationship, ct);

        return result switch
        {
            PatientLinkResponse link => TypedResults.Created(
                $"/api/patients/{patientId}/links",
                new CreateLinkResponse(link.AccountId, patientId, link.Relationship, link.LinkedAt)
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
