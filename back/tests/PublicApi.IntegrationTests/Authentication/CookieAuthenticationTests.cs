using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using PublicApi.Endpoints.Accounts;

namespace PublicApi.IntegrationTests.Authentication;

public class CookieAuthenticationTests(WebFactory factory) : BaseIntegrationTest(factory)
{
    private readonly CookieAuthenticationOptions _cookieOptions = factory
        .Services.GetRequiredService<IOptionsMonitor<CookieAuthenticationOptions>>()
        .Get(CookieAuthenticationDefaults.AuthenticationScheme);

    [Fact]
    public async Task NoCookie_ReturnsUnauthorized()
    {
        var response = await _client.GetAsync("/accounts/me", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task InvalidCookie_ReturnsUnauthorized()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/accounts/me");
        request.Headers.Add("Cookie", "revomed_session=invalid-session");

        var response = await _client.SendAsync(request, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ValidCookie_ReturnsUserFromCookie()
    {
        var userId = Random.Shared.Next(70_000, 80_000);
        var cookie = CreateCookie(userId, "cookie@example.com", "Medic");

        using var request = new HttpRequestMessage(HttpMethod.Get, "/accounts/me");
        request.Headers.Add("Cookie", $"revomed_session={cookie}");

        var response = await _client.SendAsync(request, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var me = await response.Content.ReadFromJsonAsync<Me.MeResponse>(
            cancellationToken: TestContext.Current.CancellationToken
        );
        Assert.NotNull(me);
        Assert.Equal(userId, me!.UserId);
        Assert.Equal("cookie@example.com", me.Email);
        Assert.Equal("Medic", me.UserRole);
    }

    [Fact]
    public async Task Logout_WithoutSession_ClearsCookieAndReturnsOk()
    {
        var response = await _client.PostAsync(
            "/accounts/logout",
            null,
            TestContext.Current.CancellationToken
        );

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(response.Headers.TryGetValues("Set-Cookie", out var cookies));
        Assert.Contains(cookies!, cookie => cookie.StartsWith("revomed_session="));
    }

    private string CreateCookie(int userId, string email, string userRole)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Email, email),
            new Claim(ClaimTypes.Role, userRole),
        };

        var principal = new ClaimsPrincipal(
            new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)
        );

        var properties = new AuthenticationProperties { IsPersistent = true };

        var ticket = new AuthenticationTicket(
            principal,
            properties,
            CookieAuthenticationDefaults.AuthenticationScheme
        );

        return _cookieOptions.TicketDataFormat.Protect(ticket);
    }
}
