using Domain.Entities.Users;
using Domain.Enums;
using FluentValidation;
using Infrastructure.Identity;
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
        string? Patronymic,
        string Email,
        DateOnly Birthday,
        Gender Gender,
        BloodType BloodType,
        string Idnp,
        string Job,
        string StreetAddress,
        string Country,
        string Phone,
        string? InsurancePolicy
    );

    public class CreateRequestValidator : AbstractValidator<CreateRequest>
    {
        public CreateRequestValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty().MaximumLength(30);
            RuleFor(x => x.LastName).NotEmpty().MaximumLength(30);
            RuleFor(x => x.Patronymic).MaximumLength(30);
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Birthday).NotEmpty().GreaterThan(new DateOnly(1900, 1, 1));
            RuleFor(x => x.Gender).IsInEnum();
            RuleFor(x => x.BloodType).IsInEnum();
            RuleFor(x => x.Idnp).NotEmpty().Length(13);
            RuleFor(x => x.Job).NotEmpty().MaximumLength(30);
            RuleFor(x => x.StreetAddress).NotEmpty().MaximumLength(30);
            RuleFor(x => x.Country).NotEmpty().MaximumLength(30);
            RuleFor(x => x.Phone).NotEmpty().MaximumLength(15);
            RuleFor(x => x.InsurancePolicy).MaximumLength(15);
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
        IAccountService accountService,
        CancellationToken ct
    )
    {
        var account = new Account
        {
            UserName = request.Email,
            Email = request.Email,
            PhoneNumber = request.Phone,
            Status = AccountStatus.Pending,
            Role = UserRole.Patient,
            EmailConfirmed = false,
        };

        var result = await accountService.CreateWithProfileAsync(account, request.Adapt<Patient>(), ct);
        if (!result.IsSuccessful)
            return Problems.BadRequest(result.Error);

        return TypedResults.Created();
    }
}
