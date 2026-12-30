using Domain.Entities.Users;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Identity;

public static class IdentitySeeder
{
    public static async Task SeedAsync(
        IServiceProvider services,
        IConfiguration configuration,
        ILogger logger
    )
    {
        using var scope = services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Account>>();
        var db = scope.ServiceProvider.GetRequiredService<PostgresDbContext>();

        var adminExists = await userManager.Users.AnyAsync(u => u.Role == UserRole.Admin);
        if (adminExists)
            return;

        var email = configuration["BootstrapAdmin:Email"];
        var password = configuration["BootstrapAdmin:Password"];

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning(
                "No Admin account exists and BootstrapAdmin credentials are not configured. "
                    + "Set BootstrapAdmin:Email and BootstrapAdmin:Password to provision the first admin."
            );
            return;
        }

        await using var transaction = await db.Database.BeginTransactionAsync();

        var account = new Account
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            Status = AccountStatus.Active,
            Role = UserRole.Admin,
        };

        var createResult = await userManager.CreateAsync(account, password);
        if (!createResult.Succeeded)
        {
            logger.LogError(
                "Failed to create the bootstrap admin: {Errors}",
                string.Join("; ", createResult.Errors.Select(e => e.Description))
            );
            return;
        }

        db.StaffProfiles.Add(
            new StaffProfile
            {
                AccountId = account.Id,
                FirstName = configuration["BootstrapAdmin:FirstName"] ?? "Admin",
                LastName = configuration["BootstrapAdmin:LastName"] ?? "Admin",
            }
        );

        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}
