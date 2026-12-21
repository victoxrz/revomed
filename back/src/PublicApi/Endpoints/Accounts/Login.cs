using FluentValidation;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PublicApi.Endpoints.Addons;

namespace PublicApi.Endpoints.Accounts;

public class Login : BaseEndpoint
{
    public record LoginRequest(string Email, string Password);

    public class LoginRequestValidator : AbstractValidator<LoginRequest>
    {
        public LoginRequestValidator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Password).NotEmpty();
        }
    }

    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app) =>
        app.MapPost(Tag.ToLower() + "/login", HandleAsync).WithValidation<LoginRequest>().AllowAnonymous();

    // Note: this is still succeptible to timing attacks, using rate limiting to mitigate it.
    private async Task<Results<ProblemHttpResult, Ok>> HandleAsync(
        [FromBody] LoginRequest request,
        UserManager<Account> userManager,
        SignInManager<Account> signInManager,
        IPasswordHasher<Account> passwordHasher
    )
    {
        var account = await userManager.FindByEmailAsync(request.Email);

        // Accounts that accepted their invitation through Google have no password hash.
        // Passing them to PasswordSignInAsync would count the attempt as a lockout
        // failure, and the resulting lockout also blocks Google sign-in.
        if (account is null || !await userManager.HasPasswordAsync(account))
            return Problems.Unauthorized("Invalid email or password.");

        var result = await signInManager.PasswordSignInAsync(
            account,
            request.Password,
            isPersistent: false,
            lockoutOnFailure: true
        );

        if (result.RequiresTwoFactor)
        {
            // TODO: Implement two-factor authentication flow
            // by redirecting to a separate endpoint
        }

        return result.Succeeded
            ? TypedResults.Ok()
            : Problems.Unauthorized("Invalid email or password.");
    }
}
