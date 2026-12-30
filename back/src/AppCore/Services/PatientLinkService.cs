using AppCore.Interfaces;
using AppCore.Interfaces.Repository;
using AppCore.Interfaces.Services;
using Domain.Entities.Users;
using Domain.Enums;

namespace AppCore.Services;

public class PatientLinkService(
    IPatientLinkRepository linkRepo,
    IPatientRepository patientRepo,
    IAccountService accountService
) : IPatientLinkService
{
    public async Task<DbResult<PatientLinkResponse>> CreateLinkAsync(
        int patientId,
        string email,
        PatientRelationship relationship,
        CancellationToken ct = default
    )
    {
        var patient = await patientRepo.GetByIdAsync(patientId, ct);
        if (patient is null)
            return new("patientNotFound");

        var accountResult = await accountService.GetAccountByEmailAsync(email, ct);
        return accountResult switch
        {
            AccountSummary account => await CreateForAccountAsync(patientId, account, relationship, ct),
            string error => new DbResult<PatientLinkResponse>(error),
        };
    }

    private async Task<DbResult<PatientLinkResponse>> CreateForAccountAsync(
        int patientId,
        AccountSummary account,
        PatientRelationship relationship,
        CancellationToken ct
    )
    {
        if (account.Role.IsStaff())
            return "staffAccountNotAllowed";

        if (account.Status == AccountStatus.Suspended)
            return "clientSuspended";

        if (
            relationship == PatientRelationship.Self
            && await linkRepo.HasActiveSelfLinkAsync(patientId, account.Id, ct)
        )
            return "selfLinkAlreadyExists";

        var linkResult = await linkRepo.AddAsync(
            new PatientLink
            {
                PatientId = patientId,
                AccountId = account.Id,
                Relationship = relationship,
            },
            ct
        );

        return linkResult switch
        {
            PatientLink link => new(
                new PatientLinkResponse(
                    account.Id,
                    account.Email,
                    account.Status,
                    link.Relationship,
                    link.CreatedAt,
                    null
                )
            ),
            string error => new DbResult<PatientLinkResponse>(error),
        };
    }

    public async Task<DbResult<PatientLinkListResponse>> ListLinksAsync(
        int patientId,
        bool includeEnded,
        CancellationToken ct = default
    )
    {
        var patient = await patientRepo.GetByIdAsync(patientId, ct);
        if (patient is null)
            return "patientNotFound";

        var links = await linkRepo.ListByPatientIdAsync(patientId, includeEnded, ct);
        return new PatientLinkListResponse(links);
    }

    public async Task<DbResult<Success>> RevokeLinkAsync(
        int patientId,
        int accountId,
        CancellationToken ct = default
    )
    {
        var revoked = await linkRepo.RevokeAsync(patientId, accountId, ct);
        return revoked ? new Success() : "linkNotFound";
    }
}
