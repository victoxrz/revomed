using AppCore.Interfaces;
using AppCore.Interfaces.Repository;
using AppCore.Interfaces.Services;
using Domain.Entities.Visits;
using EntityFramework.Exceptions.Common;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class VisitRepository(PostgresDbContext context, IProcessVisitService service)
    : BaseRepository<Visit>(context),
        IVisitRepository
{
    public new async Task<MightFail<bool>> AddAsync(Visit entity)
    {
        var template = await _context
            .Templates.Where(e => e.Id == entity.TemplateId)
            .AsNoTracking()
            .SingleOrDefaultAsync();

        if (template is null)
            return new(error: "Template with this ID not found");

        if (!entity.FollowsTemplate(template))
            return new(error: "Visit does not follow the template");

        if (template.RequireTriage)
        {
            var triage = await _context
                .Triages.Where(e => e.PatientId == entity.PatientId)
                .OrderByDescending(e => e.UpdatedAt)
                .FirstOrDefaultAsync();
            //  || (DateTime.UtcNow - triage.CreatedAt).TotalDays > 1
            if (triage == null)
                return new(error: "No valid triage was found");

            entity.TriageId = triage.Id;
        }

        try
        {
            await base.AddAsync(entity);
        }
        catch (ReferenceConstraintException ex)
            when (ex.ConstraintName == DbConstraints.Visits.TemplateForeignKey)
        {
            return new(error: "Template with this ID not found");
        }
        catch (ReferenceConstraintException ex)
            when (ex.ConstraintName == DbConstraints.Visits.PatientForeignKey)
        {
            return new(error: "Patient with this ID not found");
        }
        catch (ReferenceConstraintException ex)
            when (ex.ConstraintName == DbConstraints.Visits.TriageForeignKey)
        {
            return new(error: "No valid triage was found");
        }

        await service.ProcessAsync(entity);

        return new(data: true);
    }

    public IQueryable<Visit> GetByPatientId(int patientId)
    {
        return _context.Visits.Where(e => e.PatientId == patientId);
    }

    public IQueryable<Visit> GetById(int id) => _context.Visits.Where(e => e.Id == id);
}
