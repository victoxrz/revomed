using System.Net;
using Domain.Enums;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace PublicApi.IntegrationTests.Users;

public class LoginTests : BaseIntegrationTest
{
    private const string _testEmail = "test@gmail.com";
    private const string _testPassword = "Parolasecreta1";

    public LoginTests(WebFactory factory)
        : base(factory)
    {
        factory.SeedData(
            (db, services) =>
            {
                db.Database.ExecuteSql($"TRUNCATE TABLE \"Accounts\" RESTART IDENTITY CASCADE;");

                var userManager = services.GetRequiredService<UserManager<Account>>();

                var account = new Account
                {
                    UserName = _testEmail,
                    Email = _testEmail,
                    EmailConfirmed = true,
                    Status = AccountStatus.Active,
                    Role = UserRole.Medic,
                };

                userManager.CreateAsync(account, _testPassword).GetAwaiter().GetResult();
            }
        );
    }

    [Fact]
    public async Task Login_ValidCredentials_SetsCookie()
    {
        // Arrange
        var formContent = new FormUrlEncodedContent([
            new("Email", _testEmail),
            new("Password", _testPassword),
        ]);

        // Act
        var response = await _client.PostAsync(
            "/accounts/login",
            formContent,
            TestContext.Current.CancellationToken
        );

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(response.Headers.TryGetValues("Set-Cookie", out var cookies));
        Assert.Contains(cookies!, cookie => cookie.StartsWith("revomed_session="));
    }

    [Fact]
    public async Task Login_InvalidPassword_ReturnsUnauthorized()
    {
        // Arrange
        var formContent = new FormUrlEncodedContent([
            new("Email", _testEmail),
            new("Password", _testPassword + "cfvg"),
        ]);

        // Act
        var response = await _client.PostAsync(
            "/accounts/login",
            formContent,
            TestContext.Current.CancellationToken
        );

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<Microsoft.AspNetCore.Mvc.ProblemDetails>(
            cancellationToken: TestContext.Current.CancellationToken
        );
        Assert.Equal("Invalid email or password.", problem!.Detail);
    }

    [Fact]
    public async Task Login_InvalidEmail_ReturnsUnauthorized()
    {
        // Arrange
        var formContent = new FormUrlEncodedContent([
            new("Email", _testEmail + "dass"),
            new("Password", _testPassword),
        ]);

        // Act
        var response = await _client.PostAsync(
            "/accounts/login",
            formContent,
            TestContext.Current.CancellationToken
        );

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<Microsoft.AspNetCore.Mvc.ProblemDetails>(
            cancellationToken: TestContext.Current.CancellationToken
        );
        Assert.Equal("Invalid email or password.", problem!.Detail);
    }
}
