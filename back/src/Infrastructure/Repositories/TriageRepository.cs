using AppCore.Interfaces;
using AppCore.Interfaces.Repository;
using Domain.Entities.Visits;
using EntityFramework.Exceptions.Common;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class TriageRepository(PostgresDbContext context) : BaseRepository<Triage>(context), ITriageRepository
{
    public new async Task<MightFail<bool>> AddAsync(Triage triage)
    {
        try
        {
            await base.AddAsync(triage);
            return new(data: true);
        }
        catch (ReferenceConstraintException ex)
            when (ex.ConstraintName == DbConstraints.Triages.PatientForeignKey)
        {
            return new(error: "Patient does not exist");
        }
    }

    public async Task<Triage?> GetByPatientId(int patientId, CancellationToken ct = default)
    {
        return await _context
            .Triages.Where(t => t.PatientId == patientId)
            .OrderByDescending(e => e.CreatedAt)
            .FirstOrDefaultAsync(ct);
    }
}
