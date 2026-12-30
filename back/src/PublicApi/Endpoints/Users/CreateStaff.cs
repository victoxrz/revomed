using AppCore.Interfaces.Services;
using Domain.Enums;
using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Users;

public class CreateStaff : BaseEndpoint
{
    public record CreateStaffRequest(
        string FirstName,
        string LastName,
        string Email,
        string? PhoneNumber,
        UserRole Role,
        string? Specialty
    );

    public class CreateStaffRequestValidator : AbstractValidator<CreateStaffRequest>
    {
        public CreateStaffRequestValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty().MaximumLength(30);
            RuleFor(x => x.LastName).NotEmpty().MaximumLength(30);
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.PhoneNumber).MaximumLength(20);
            RuleFor(x => x.Role).Must(role => role.IsStaff()).WithMessage("Only staff roles can be created.");
            RuleFor(x => x.Specialty).NotEmpty().When(x => x.Role == UserRole.Medic);
        }
    }

    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app) =>
        app.MapPost(Tag.ToLower() + "/staff", HandleAsync)
            .WithValidation<CreateStaffRequest>()
            .RequireRoles(UserRole.Admin);

    private async Task<Results<ProblemHttpResult, Created>> HandleAsync(
        [FromBody] CreateStaffRequest request,
        IAccountService accountService,
        CancellationToken ct
    )
    {
        var result = await accountService.CreateStaffAsync(
            new(
                request.FirstName,
                request.LastName,
                request.Email,
                request.PhoneNumber,
                request.Role,
                request.Specialty
            ),
            ct
        );

        return result switch
        {
            string error => Problems.BadRequest(error),
            _ => TypedResults.Created(),
        };
    }
}
