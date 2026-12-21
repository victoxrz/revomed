using Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Identity;

public class Account : IdentityUser<int>
{
    public AccountStatus Status { get; set; } = AccountStatus.Pending;

    public UserRole Role { get; set; }
}
