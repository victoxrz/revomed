using Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Identity;

/// <summary>
/// Identity only allows an account to sign in when it is active.
/// Invited and suspended accounts are rejected through
/// <see cref="IdentityOptions.SignInOptions.RequireConfirmedAccount"/>.
/// </summary>
public class AccountConfirmation : IUserConfirmation<Account>
{
    public Task<bool> IsConfirmedAsync(UserManager<Account> manager, Account user)
    {
        return Task.FromResult(user.Status == AccountStatus.Active);
    }
}
