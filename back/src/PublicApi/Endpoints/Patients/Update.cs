using AppCore.Interfaces.Repository;
using Domain.Enums;
using FluentValidation;
using Infrastructure.Data;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Patients;

public class Update : BaseEndpoint
{
    public record UpdateRequest(
        string FirstName,
        string LastName,
        DateOnly Birthday,
        Domain.Enums.Gender Gender,
        string Patronymic,
        string Email,
        Domain.Enums.BloodType BloodType,
        string Idnp,
        string Job,
        string StreetAddress,
        string Country,
        string Phone,
        string InsurancePolicy
    );

    public class UpdateRequestValidator : AbstractValidator<UpdateRequest>
    {
        public UpdateRequestValidator()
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
            RuleFor(x => x.InsurancePolicy).NotEmpty().MaximumLength(15);
        }
    }

    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app) =>
        app.MapPut(Tag.ToLower() + "/{id}", HandleAsync)
            .WithValidation<UpdateRequest>()
            .RequireRoles(UserRole.Assistant);

    private async Task<Results<ProblemHttpResult, Ok<UpdateRequest>>> HandleAsync(
        [FromBody] UpdateRequest request,
        [FromRoute] int id,
        PostgresDbContext db,
        UserManager<Account> userManager,
        IPatientRepository repo,
        CancellationToken ct
    )
    {
        var patient = await repo.GetByIdAsync(id, ct);
        if (patient is null)
            return Problems.NotFound();

        var account = await userManager.FindByIdAsync(id.ToString());
        if (account is null)
            return Problems.NotFound();

        await using var transaction = await db.Database.BeginTransactionAsync(ct);

        account.Email = request.Email;
        account.UserName = request.Email;
        account.PhoneNumber = request.Phone;

        var updateAccountResult = await userManager.UpdateAsync(account);
        if (!updateAccountResult.Succeeded)
        {
            await transaction.RollbackAsync(ct);
            return Problems.BadRequest(
                string.Join(" ", updateAccountResult.Errors.Select(e => e.Description))
            );
        }

        patient.FirstName = request.FirstName;
        patient.LastName = request.LastName;
        patient.Patronymic = request.Patronymic;
        patient.Birthday = request.Birthday;
        patient.Gender = request.Gender;
        patient.BloodType = request.BloodType;
        patient.Idnp = request.Idnp;
        patient.Job = request.Job;
        patient.StreetAddress = request.StreetAddress;
        patient.Country = request.Country;
        patient.InsurancePolicy = request.InsurancePolicy;

        var response = await repo.UpdateAsync(patient);
        if (!response.IsSuccessful)
        {
            await transaction.RollbackAsync(ct);
            return Problems.BadRequest(response.Error);
        }

        await transaction.CommitAsync(ct);

        return TypedResults.Ok(request);
    }
}
