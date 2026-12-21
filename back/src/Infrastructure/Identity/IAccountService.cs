using AppCore.Interfaces;
using Domain.Entities.Users;
using Domain.Enums;

namespace Infrastructure.Identity;

public interface IAccountService
{
    Task<MightFail<Account>> CreateWithProfileAsync(
        Account account,
        Profile profile,
        CancellationToken ct = default
    );

    Task SetStatusAsync(Account account, AccountStatus status);
}
