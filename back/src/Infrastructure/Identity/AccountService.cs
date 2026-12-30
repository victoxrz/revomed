using AppCore.Interfaces;
using AppCore.Interfaces.Services;
using Domain.Entities.Users;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Identity;

public class AccountService(UserManager<Account> userManager, PostgresDbContext db, IConfiguration config)
    : IAccountService
{
    public async Task<DbResult<Success>> CreateStaffAsync(
        CreateStaffCommand command,
        CancellationToken ct = default
    )
    {
        var account = new Account
        {
            UserName = command.Email,
            Email = command.Email,
            PhoneNumber = command.PhoneNumber,
            Status = AccountStatus.Created,
            Role = command.Role,
            EmailConfirmed = false,
        };

        StaffProfile profile =
            command.Role == UserRole.Medic
                ? new Medic
                {
                    FirstName = command.FirstName,
                    LastName = command.LastName,
                    Specialty = command.Specialty ?? string.Empty,
                }
                : new StaffProfile { FirstName = command.FirstName, LastName = command.LastName };

        await using var transaction = await db.Database.BeginTransactionAsync(ct);

        var createResult = await userManager.CreateAsync(account);
        if (!createResult.Succeeded)
        {
            await transaction.RollbackAsync(ct);
            return string.Join(" ", createResult.Errors.Select(e => e.Description));
        }

        profile.AccountId = account.Id;

        db.StaffProfiles.Add(profile);
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        return new Success();
    }

    public async Task<DbResult<Success>> SetStaffStatusAsync(
        int id,
        AccountStatus status,
        CancellationToken ct = default
    )
    {
        var account = await userManager.FindByIdAsync(id.ToString());
        if (account is null || !account.Role.IsStaff())
            return "staffNotFound";

        account.Status = status;
        await userManager.UpdateAsync(account);
        await userManager.UpdateSecurityStampAsync(account);

        return new Success();
    }

    public async Task<PagedResult<StaffListItem>> GetStaffAsync(
        int page,
        int pageSize,
        CancellationToken ct = default
    )
    {
        var query = db.Users.AsNoTracking().Where(account => account.Role != UserRole.Client);
        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderBy(account => account.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(account => new StaffListItem(
                account.Id,
                account.Email ?? "",
                account.PhoneNumber,
                account.Role,
                account.Status
            ))
            .ToListAsync(ct);

        return new(items, totalCount);
    }

    public async Task<DbResult<StaffDetailsResponse>> GetStaffByIdAsync(
        int id,
        CancellationToken ct = default
    )
    {
        var row = await db
            .Users.AsNoTracking()
            .Where(account => account.Id == id && account.Role != UserRole.Client)
            .Join(
                db.StaffProfiles,
                account => account.Id,
                profile => profile.AccountId,
                (account, profile) => new { Account = account, Profile = profile }
            )
            .SingleOrDefaultAsync(ct);

        if (row is null)
            return "notFound";

        return new StaffDetailsResponse(
            row.Account.Id,
            row.Account.Email ?? string.Empty,
            row.Profile.FirstName,
            row.Profile.LastName,
            row.Account.PhoneNumber,
            row.Account.Role,
            row.Account.Status,
            row.Profile is Medic medic ? medic.Specialty : null
        );
    }

    public async Task<DbResult<InviteLinkResponse>> InviteStaffAsync(int id, CancellationToken ct = default)
    {
        var account = await userManager.FindByIdAsync(id.ToString());
        if (account is null || !account.Role.IsStaff())
            return "staffNotFound";

        var tokenResult = await userManager.GenerateInvitationTokenAsync(account);
        return tokenResult switch
        {
            InvitationToken token => new InviteLinkResponse(BuildInviteLink(account.Id, token.Value)),
            string error => error,
        };
    }

    public async Task<PagedResult<ClientListItem>> GetClientsAsync(
        int page,
        int pageSize,
        CancellationToken ct = default
    )
    {
        var query = db.Users.AsNoTracking().Where(account => account.Role == UserRole.Client);
        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderBy(account => account.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(account => new ClientListItem(
                account.Id,
                account.Email ?? "",
                account.PhoneNumber,
                account.Status
            ))
            .ToListAsync(ct);

        return new(items, totalCount);
    }

    public async Task<DbResult<ClientDetailsResponse>> GetClientByIdAsync(
        int accountId,
        CancellationToken ct = default
    )
    {
        var account = await db.Users.AsNoTracking().SingleOrDefaultAsync(a => a.Id == accountId, ct);

        if (account is null || account.Role.IsStaff())
            return $"Account with ID {accountId} not found.";

        var links = await db
            .PatientLinks.AsNoTracking()
            .Include(link => link.Patient)
            .Where(link => link.AccountId == accountId && link.EndedAt == null)
            .ToListAsync(ct);

        var patients = links
            .Select(link => new LinkedPatient(
                link.PatientId,
                link.Patient.FirstName,
                link.Patient.LastName,
                link.Relationship,
                link.CreatedAt
            ))
            .ToList();

        return new ClientDetailsResponse(
            account.Id,
            account.Email ?? string.Empty,
            account.PhoneNumber,
            account.Status,
            patients
        );
    }

    public async Task<DbResult<ClientInviteResponse>> InviteClientAsync(
        string email,
        CancellationToken ct = default
    )
    {
        var normalizedEmail = email.Trim();
        var account = await userManager.FindByEmailAsync(normalizedEmail);

        if (account is null)
        {
            account = new Account
            {
                UserName = normalizedEmail,
                Email = normalizedEmail,
                Status = AccountStatus.Created,
                Role = UserRole.Client,
                EmailConfirmed = false,
            };

            var createResult = await userManager.CreateAsync(account);
            if (!createResult.Succeeded)
                return "emailAlreadyRegistered";
        }
        else
        {
            if (account.Role.IsStaff())
                return "staffAccount";
            if (account.Status == AccountStatus.Active)
                return "clientAlreadyActive";
            if (account.Status == AccountStatus.Suspended)
                return "clientSuspended";
        }

        var tokenResult = await userManager.GenerateInvitationTokenAsync(account);
        return tokenResult switch
        {
            InvitationToken token => new ClientInviteResponse(
                account.Id,
                BuildInviteLink(account.Id, token.Value)
            ),
            string error => error,
        };
    }

    public async Task<DbResult<AccountSummary>> GetAccountByEmailAsync(
        string email,
        CancellationToken ct = default
    )
    {
        var account = await userManager.FindByEmailAsync(email.Trim());
        if (account is null)
            return "clientNotFound";

        return new AccountSummary(account.Id, account.Email ?? string.Empty, account.Role, account.Status);
    }

    private string BuildInviteLink(int accountId, string token)
    {
        var encoded = InvitationExtensions.EncodeToken(token);
        return InvitationExtensions
            .GetAcceptanceLink(config["FrontendBaseUrl"]!, accountId, encoded)
            .ToString();
    }
}
