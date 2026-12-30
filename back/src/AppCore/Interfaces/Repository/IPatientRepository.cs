using AppCore.Interfaces;
using Domain.Entities.Users;

namespace AppCore.Interfaces.Repository;

public record PatientListItem(int Id, string FirstName, string LastName, string? IdnpSuffix);

public interface IPatientRepository
{
    Task<MightFail<bool>> AddAsync(Patient pacient);

    // maybe not bool
    Task<bool> DeleteAsync(Patient patient);
    Task<Patient?> GetByIdAsync(int id, CancellationToken ct = default);

    // maybe not bool
    Task<MightFail<bool>> UpdateAsync(Patient patient);

    //Task<Patient?> GetByUserIdAsync(int userId, CancellationToken ct = default);
    IQueryable<Patient> GetAll();

    Task<PagedResult<PatientListItem>> GetPagedAsync(int page, int pageSize, CancellationToken ct = default);
}
