using AppCore.Interfaces;
using AppCore.Interfaces.Repository;
using Domain.Entities.Users;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Identity;

public class AccountService(
    UserManager<Account> userManager,
    PostgresDbContext db,
    IPatientRepository patientRepository
) : IAccountService
{
    public async Task<MightFail<Account>> CreateWithProfileAsync(
        Account account,
        Profile profile,
        CancellationToken ct = default
    )
    {
        await using var transaction = await db.Database.BeginTransactionAsync(ct);

        var createResult = await userManager.CreateAsync(account);
        if (!createResult.Succeeded)
        {
            await transaction.RollbackAsync(ct);
            return new(error: string.Join(" ", createResult.Errors.Select(e => e.Description)));
        }

        profile.AccountId = account.Id;

        if (profile is Patient patient)
        {
            var response = await patientRepository.AddAsync(patient);
            if (!response.IsSuccessful)
            {
                await transaction.RollbackAsync(ct);
                return new(error: response.Error!);
            }
        }
        else
        {
            db.Profiles.Add(profile);
            await db.SaveChangesAsync(ct);
        }

        await transaction.CommitAsync(ct);

        return new(data: account);
    }

    public async Task SetStatusAsync(Account account, AccountStatus status)
    {
        account.Status = status;
        await userManager.UpdateAsync(account);
        await userManager.UpdateSecurityStampAsync(account);
    }
}
