using Infrastructure.Identity;

namespace PublicApi;

public sealed class IdentitySeedHostedService(
    IServiceProvider services,
    IConfiguration configuration,
    ILogger<IdentitySeedHostedService> logger
) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        try
        {
            await IdentitySeeder.SeedAsync(services, configuration, logger);
        }
        catch (Exception ex)
        {
            // Keep the host and build-time tooling usable even when the database is unavailable.
            logger.LogError(ex, "Identity seeding failed. The application will continue.");
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
