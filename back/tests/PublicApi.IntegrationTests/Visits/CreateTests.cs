using System.Net;
using System.Net.Http.Json;
using Domain.Entities.Users;
using Domain.Enums;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PublicApi.Endpoints.Visits;

namespace PublicApi.IntegrationTests.Visits;

public class CreateTests : BaseIntegrationTest
{
    private const string MedicEmail = "medic@gmail.com";
    private const string MedicPassword = "Medicmedic1";
    private const string UserEmail = "user@gmail.com";
    private const string UserPassword = "Useruser1";

    public CreateTests(WebFactory factory)
        : base(factory)
    {
        factory.SeedData(
            (db, services) =>
            {
                // Clear existing data
                db.Database.ExecuteSql($"TRUNCATE TABLE \"Accounts\" RESTART IDENTITY CASCADE;");
                db.Database.ExecuteSql($"TRUNCATE TABLE \"Templates\" RESTART IDENTITY CASCADE;");

                var userManager = services.GetRequiredService<UserManager<Account>>();

                var medic = new Account
                {
                    UserName = MedicEmail,
                    Email = MedicEmail,
                    EmailConfirmed = true,
                    Status = AccountStatus.Active,
                    Role = UserRole.Medic,
                };

                userManager.CreateAsync(medic, MedicPassword).GetAwaiter().GetResult();

                db.Medics.Add(new Medic { AccountId = medic.Id, Specialty = "Cardiology" });

                var user = new Account
                {
                    UserName = UserEmail,
                    Email = UserEmail,
                    EmailConfirmed = true,
                    Status = AccountStatus.Active,
                    Role = UserRole.Assistant,
                };

                userManager.CreateAsync(user, UserPassword).GetAwaiter().GetResult();

                var patientAccount = new Account
                {
                    UserName = "patient@gmail.com",
                    Email = "patient@gmail.com",
                    EmailConfirmed = true,
                    Status = AccountStatus.Active,
                    Role = UserRole.Client,
                };

                userManager.CreateAsync(patientAccount, "Patient123").GetAwaiter().GetResult();

                var patient = new Patient
                {
                    AccountId = patientAccount.Id,
                    Relationship = Domain.Enums.PatientRelationship.Self,
                    FirstName = "Test",
                    LastName = "Patient",
                    Birthday = DateOnly.FromDateTime(DateTime.Now.AddYears(-30)),
                    Gender = Domain.Enums.Gender.Male,
                    ContactPhone = "123456789",
                    BloodType = Domain.Enums.BloodType.ABmin,
                    Country = "MD",
                    StreetAddress = "StreetAddress",
                    Idnp = "1234567890123",
                };

                db.Patients.Add(patient);

                db.Templates.Add(
                    new()
                    {
                        Name = "General Checkup",
                        RequireTriage = false,
                        Titles =
                        [
                            ["Title 1", "Subtitle 1"],
                            ["Title 2"],
                        ],
                    }
                );

                db.SaveChanges();
            }
        );
    }

    [Fact]
    public async Task CreateVisit_NonMedicUser_ReturnsForbidden()
    {
        // Arrange
        var request = new Create.CreateRequest(1, 1, new() { ["1-0"] = "for title 2" });
        await AuthenticateAsync(UserEmail, UserPassword);

        // Act
        var response = await _client.PostAsJsonAsync(
            "/visits/create",
            request,
            TestContext.Current.CancellationToken
        );

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task CreateVisit_MedicUserDoesntFollowTemplate_ReturnsBadRequest()
    {
        // Arrange
        var request = new Create.CreateRequest(1, 1, new() { ["1-100"] = "for title 1, it can't have data" });
        await AuthenticateAsync(MedicEmail, MedicPassword);

        // Act
        var response = await _client.PostAsJsonAsync(
            "/visits/create",
            request,
            cancellationToken: TestContext.Current.CancellationToken
        );

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var responseContent =
            await response.Content.ReadFromJsonAsync<Microsoft.AspNetCore.Mvc.ProblemDetails>(
                cancellationToken: TestContext.Current.CancellationToken
            );
        Assert.Equal("Visit does not follow the template", responseContent!.Detail);
    }

    [Fact]
    public async Task CreateVisit_ValidRequest_ReturnsCreated()
    {
        // Arrange
        var request = new Create.CreateRequest(1, 1, new() { ["1-0"] = "for title 2, it can have data" });
        await AuthenticateAsync(MedicEmail, MedicPassword);

        // Act
        var response = await _client.PostAsJsonAsync(
            "/visits/create",
            request,
            cancellationToken: TestContext.Current.CancellationToken
        );

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    private async Task AuthenticateAsync(string email, string password)
    {
        var formContent = new FormUrlEncodedContent([new("Email", email), new("Password", password)]);

        var response = await _client.PostAsync("/accounts/login", formContent);
        response.EnsureSuccessStatusCode();

        Assert.True(response.Headers.TryGetValues("Set-Cookie", out var cookies));
        var cookie = cookies!.First().Split(';', 2)[0];
        Assert.StartsWith("revomed_session=", cookie);

        _client.DefaultRequestHeaders.Add("Cookie", cookie);
    }
}
