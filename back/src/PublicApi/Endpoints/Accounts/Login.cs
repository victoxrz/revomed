using AppCore.Interfaces.Repository;
using FluentValidation;
using Infrastructure.Extensions;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using PublicApi.Authentication;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Accounts;

public class Login : BaseEndpoint
{
    public record LoginRequest(string Email, string Password);

    public record LoginResponse(int UserId, string Email, string UserRole);

    public class LoginRequestValidator : AbstractValidator<LoginRequest>
    {
        public LoginRequestValidator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Password).NotEmpty();
        }
    }

    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app)
    {
        return app.MapPost(Tag.ToLower() + "/login", HandleAsync)
            .WithValidation<LoginRequest>()
            .AllowAnonymous()
            .WithTags(Tag);
    }

    private async Task<Results<UnauthorizedHttpResult, Ok<LoginResponse>>> HandleAsync(
        LoginRequest request,
        HttpContext httpContext,
        HashProvider hashProvider,
        IUserRepository repo
    )
    {
        var user = await repo.FindByEmail(request.Email).SingleOrDefaultAsync();

        if (user == null || !hashProvider.Verify(request.Password, user.Password))
        {
            return TypedResults.Unauthorized();
        }

        await httpContext.SignInUserAsync(user);

        return TypedResults.Ok(new LoginResponse(user.Id, user.Email, user.UserRole.ToString()));
    }
}
