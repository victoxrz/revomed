using AppCore.Interfaces;
using AppCore.Interfaces.Repository;
using AppCore.Interfaces.Services;
using Domain.Entities.Users;
using EntityFramework.Exceptions.Common;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Users;

public class PatientLinkRepository(PostgresDbContext context)
    : BaseRepository<PatientLink>(context),
        IPatientLinkRepository
{
    public async Task<IReadOnlyList<PatientLinkResponse>> ListByPatientIdAsync(
        int patientId,
        bool includeEnded,
        CancellationToken ct = default
    )
    {
        var query = _context.PatientLinks.AsNoTracking().Where(link => link.PatientId == patientId);
        if (!includeEnded)
            query = query.IgnoreQueryFilters();

        return await query
            .Join(
                _context.Users.AsNoTracking(),
                link => link.AccountId,
                account => account.Id,
                (link, account) => new { Link = link, Account = account }
            )
            .OrderBy(x => x.Link.EndedAt != null)
            .ThenByDescending(x => x.Link.CreatedAt)
            .Select(x => new PatientLinkResponse(
                x.Account.Id,
                x.Account.Email ?? string.Empty,
                x.Account.Status,
                x.Link.Relationship,
                x.Link.CreatedAt,
                x.Link.EndedAt
            ))
            .ToListAsync(ct);
    }

    public Task<bool> HasActiveSelfLinkAsync(int patientId, int accountId, CancellationToken ct = default)
    {
        return _context.PatientLinks.AnyAsync(
            link =>
                link.Relationship == Domain.Enums.PatientRelationship.Self
                && (link.PatientId == patientId || link.AccountId == accountId),
            ct
        );
    }

    public async Task<DbResult<PatientLink>> AddAsync(PatientLink link, CancellationToken ct = default)
    {
        try
        {
            await base.AddAsync(link);
            return new(link);
        }
        catch (UniqueConstraintException ex)
            when (ex.ConstraintName == DbConstraints.PatientLinks.ActivePairUniqueIndex)
        {
            return new("linkAlreadyExists");
        }
    }

    public async Task<bool> RevokeAsync(int patientId, int accountId, CancellationToken ct = default)
    {
        var link = await _context.PatientLinks.SingleOrDefaultAsync(
            link => link.PatientId == patientId && link.AccountId == accountId,
            ct
        );
        if (link is null)
            return false;

        link.Revoke();
        await _context.SaveChangesAsync(ct);
        return true;
    }
}
