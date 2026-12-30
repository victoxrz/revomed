using AppCore.Interfaces;
using Domain.Enums;

namespace AppCore.Interfaces.Services;

public record LinkedPatient(
    int PatientId,
    string FirstName,
    string LastName,
    PatientRelationship Relationship,
    DateTime LinkedAt
);

public record ClientDetailsResponse(
    int Id,
    string Email,
    string? PhoneNumber,
    AccountStatus Status,
    IReadOnlyList<LinkedPatient> Patients
);

public record ClientListItem(int Id, string Email, string? PhoneNumber, AccountStatus Status);

public record StaffListItem(int Id, string Email, string? PhoneNumber, UserRole Role, AccountStatus Status);

public record StaffDetailsResponse(
    int Id,
    string Email,
    string FirstName,
    string LastName,
    string? Phone,
    UserRole Role,
    AccountStatus Status,
    string? Specialty
);

public record CreateStaffCommand(
    string FirstName,
    string LastName,
    string Email,
    string? PhoneNumber,
    UserRole Role,
    string? Specialty
);

public record AccountSummary(int Id, string Email, UserRole Role, AccountStatus Status);

public record InviteLinkResponse(string AcceptanceLink);

public record ClientInviteResponse(int AccountId, string AcceptanceLink);

public interface IAccountService
{
    Task<DbResult<Success>> CreateStaffAsync(CreateStaffCommand command, CancellationToken ct = default);

    Task<DbResult<Success>> SetStaffStatusAsync(int id, AccountStatus status, CancellationToken ct = default);

    Task<PagedResult<StaffListItem>> GetStaffAsync(int page, int pageSize, CancellationToken ct = default);

    Task<DbResult<StaffDetailsResponse>> GetStaffByIdAsync(int id, CancellationToken ct = default);

    Task<DbResult<InviteLinkResponse>> InviteStaffAsync(int id, CancellationToken ct = default);

    Task<PagedResult<ClientListItem>> GetClientsAsync(int page, int pageSize, CancellationToken ct = default);

    Task<DbResult<ClientDetailsResponse>> GetClientByIdAsync(int id, CancellationToken ct = default);

    Task<DbResult<ClientInviteResponse>> InviteClientAsync(string email, CancellationToken ct = default);

    Task<DbResult<AccountSummary>> GetAccountByEmailAsync(string email, CancellationToken ct = default);
}
