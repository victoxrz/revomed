using AppCore.Interfaces.Repository;
using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PublicApi.Authentication;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Accounts;

public class Signup : BaseEndpoint
{
    public record SignupRequest(string Email, string Password);

    public record SignupResponse(int UserId, string Email, string UserRole);

    public class SignupRequestValidator : AbstractValidator<SignupRequest>
    {
        public SignupRequestValidator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Password).NotEmpty();
            //.MinimumLength(8)
        }
    }

    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app)
    {
        return app.MapPost(Tag.ToLower() + "/signup", HandleAsync)
            .WithValidation<SignupRequest>()
            .AllowAnonymous()
            .WithTags(Tag);
    }

    public async Task<
        Results<Ok<SignupResponse>, InternalServerError<ErrorResponse>, BadRequest<ErrorResponse>>
    > HandleAsync([FromForm] SignupRequest request, IUserRepository repo, HttpContext httpContext)
    {
        if (await repo.SignupAsync(request.Email, request.Password))
        {
            var user = await repo.FindByEmail(request.Email).SingleOrDefaultAsync();

            if (user == null)
            {
                return TypedResults.InternalServerError(
                    new ErrorResponse("An error occurred during signup. Please try again.")
                );
            }

            await httpContext.SignInUserAsync(user);

            return TypedResults.Ok(new SignupResponse(user.Id, user.Email, user.UserRole.ToString()));
        }
        else
        {
            return TypedResults.BadRequest(
                new ErrorResponse("The provided email is already associated with an account")
            );
        }
    }
}
