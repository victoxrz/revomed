using AppCore.Interfaces.Repository;
using Domain.Enums;
using FluentValidation;
using Mapster;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Patients;

public class Update : BaseEndpoint
{
    public record UpdateRequest(
        string FirstName,
        string LastName,
        DateOnly Birthday,
        Gender Gender,
        string ContactPhone,
        string? ContactEmail,
        string? Idnp,
        BloodType? BloodType,
        string? InsurancePolicy,
        string? StreetAddress,
        string? Country
    );

    public class UpdateRequestValidator : AbstractValidator<UpdateRequest>
    {
        public UpdateRequestValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.ContactPhone).NotEmpty().MaximumLength(20);
            RuleFor(x => x.ContactEmail).EmailAddress().MaximumLength(256);
            RuleFor(x => x.Birthday)
                .GreaterThanOrEqualTo(new DateOnly(1900, 1, 1))
                .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow));
            RuleFor(x => x.Gender).IsInEnum();
            RuleFor(x => x.BloodType).IsInEnum();
            RuleFor(x => x.Idnp).Length(13).Matches("^[0-9]{13}$");
            RuleFor(x => x.InsurancePolicy).MaximumLength(30);
            RuleFor(x => x.StreetAddress).MaximumLength(200);
            RuleFor(x => x.Country).Length(2).Matches("^[A-Z]{2}$");
        }
    }

    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app) =>
        app.MapPut(Tag.ToLower() + "/{id}", HandleAsync)
            .WithValidation<UpdateRequest>()
            .RequireRoles(UserRole.Assistant);

    private async Task<Results<ProblemHttpResult, Ok<UpdateRequest>>> HandleAsync(
        [FromBody] UpdateRequest request,
        [FromRoute] int id,
        IPatientRepository repo,
        CancellationToken ct
    )
    {
        var patient = await repo.GetByIdAsync(id, ct);
        if (patient is null)
            return Problems.NotFound("patientNotFound");

        var response = await repo.UpdateAsync(request.Adapt(patient));
        if (!response.IsSuccessful)
            return Problems.BadRequest(response.Error);

        return TypedResults.Ok(request);
    }
}
