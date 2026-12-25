using Domain.Entities.Users;
using Domain.Enums;
using FluentValidation;
using Infrastructure.Identity;
using Mapster;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Users;

public class Create : BaseEndpoint
{
    public record CreateRequest(
        string FirstName,
        string LastName,
        string? Patronymic,
        string Email,
        string? PhoneNumber,
        UserRole Role,
        string? Specialty
    );

    public class CreateRequestValidator : AbstractValidator<CreateRequest>
    {
        public CreateRequestValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty().MaximumLength(30);
            RuleFor(x => x.LastName).NotEmpty().MaximumLength(30);
            RuleFor(x => x.Patronymic).MaximumLength(30);
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.PhoneNumber).MaximumLength(15);
            RuleFor(x => x.Role).Must(role => role.IsStaff()).WithMessage("Only staff roles can be created.");
            RuleFor(x => x.Specialty).NotEmpty().When(x => x.Role == UserRole.Medic);
        }
    }

    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app) =>
        app.MapPost(Tag.ToLower(), HandleAsync)
            .WithValidation<CreateRequest>()
            .RequireAuthorization()
            .RequireRoles(UserRole.Admin);

    private async Task<Results<ProblemHttpResult, Created>> HandleAsync(
        [FromBody] CreateRequest request,
        IAccountService accountService,
        CancellationToken ct
    )
    {
        var account = new Account
        {
            UserName = request.Email,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            Status = AccountStatus.Created,
            Role = request.Role,
            EmailConfirmed = false,
        };

        Profile profile = request.Role switch
        {
            UserRole.Medic => request.Adapt<Medic>(),
            _ => request.Adapt<Profile>(),
        };

        var result = await accountService.CreateWithProfileAsync(account, profile, ct);
        if (!result.IsSuccessful)
            return Problems.BadRequest(result.Error);

        return TypedResults.Created();
    }
}
