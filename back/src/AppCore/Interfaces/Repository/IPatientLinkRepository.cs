using AppCore.Interfaces;
using AppCore.Interfaces.Services;
using Domain.Entities.Users;

namespace AppCore.Interfaces.Repository;

public interface IPatientLinkRepository
{
    Task<IReadOnlyList<PatientLinkResponse>> ListByPatientIdAsync(
        int patientId,
        bool includeEnded,
        CancellationToken ct = default
    );

    Task<bool> HasActiveSelfLinkAsync(int patientId, int accountId, CancellationToken ct = default);

    Task<DbResult<PatientLink>> AddAsync(PatientLink link, CancellationToken ct = default);

    Task<bool> RevokeAsync(int patientId, int accountId, CancellationToken ct = default);
}
