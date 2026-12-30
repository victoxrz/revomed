using AppCore.Interfaces;
using AppCore.Interfaces.Repository;
using AppCore.Interfaces.Services;
using Domain.Entities.Users;
using EntityFramework.Exceptions.Common;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Users;

public class PatientRepository(PostgresDbContext context, IInsuranceProvider provider)
    : BaseRepository<Patient>(context),
        IPatientRepository
{
    public new async Task<MightFail<bool>> AddAsync(Patient entity)
    {
        try
        {
            await base.AddAsync(entity);
            return new(data: true);
        }
        catch (UniqueConstraintException ex)
            when (ex.ConstraintName == DbConstraints.Patients.IdnpUniqueIndex)
        {
            return new(error: "Patient with this IDNP already exists");
        }
    }

    public new async Task<MightFail<bool>> UpdateAsync(Patient entity)
    {
        // TODO: short-circuit this maybe
        var identifier = entity.InsurancePolicy ?? entity.Idnp;
        entity.IsInsured = identifier is null ? null : await provider.GetInsuranceStatusAsync(identifier);

        try
        {
            await base.UpdateAsync(entity);
            return new(data: true);
        }
        catch (UniqueConstraintException ex)
            when (ex.ConstraintName == DbConstraints.Patients.IdnpUniqueIndex)
        {
            return new(error: "Patient with this IDNP already exists");
        }
    }

    public async Task<PagedResult<PatientListItem>> GetPagedAsync(
        int page,
        int pageSize,
        CancellationToken ct = default
    )
    {
        var totalCount = await _context.Patients.CountAsync(ct);

        var items = await _context
            .Patients.OrderBy(p => p.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new PatientListItem(
                p.Id,
                p.FirstName,
                p.LastName,
                p.Idnp != null ? p.Idnp.Substring(p.Idnp.Length - 4) : null
            ))
            .ToListAsync(ct);

        return new(items, totalCount);
    }
}
