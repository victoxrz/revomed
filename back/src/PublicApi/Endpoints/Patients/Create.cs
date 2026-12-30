using AppCore.Interfaces.Repository;
using Domain.Entities.Users;
using Domain.Enums;
using FluentValidation;
using Mapster;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Patients;

public class Create : BaseEndpoint
{
    public record CreateRequest(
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

    public class CreateRequestValidator : AbstractValidator<CreateRequest>
    {
        public CreateRequestValidator()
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
        app.MapPost(Tag.ToLower(), HandleAsync)
            .WithValidation<CreateRequest>()
            .RequireRoles(UserRole.Medic, UserRole.Assistant);

    // JsonStringEnumConverter only works with FromBody
    // https://github.com/dotnet/aspnetcore/issues/49398
    private async Task<Results<Created, ProblemHttpResult>> HandleAsync(
        [FromBody] CreateRequest request,
        IPatientRepository repo
    )
    {
        var result = await repo.AddAsync(request.Adapt<Patient>());
        if (!result.IsSuccessful)
            return Problems.BadRequest(result.Error);

        return TypedResults.Created();
    }
}
