using AppCore.Interfaces;
using Domain.Enums;

namespace AppCore.Interfaces.Services;

public record PatientLinkResponse(
    int AccountId,
    string Email,
    AccountStatus Status,
    PatientRelationship Relationship,
    DateTime LinkedAt,
    DateTime? EndedAt
);

public record PatientLinkListResponse(IReadOnlyList<PatientLinkResponse> Links);

public interface IPatientLinkService
{
    Task<DbResult<PatientLinkResponse>> CreateLinkAsync(
        int patientId,
        string email,
        PatientRelationship relationship,
        CancellationToken ct = default
    );

    Task<DbResult<PatientLinkListResponse>> ListLinksAsync(
        int patientId,
        bool includeEnded,
        CancellationToken ct = default
    );

    Task<DbResult<Success>> RevokeLinkAsync(int patientId, int accountId, CancellationToken ct = default);
}
