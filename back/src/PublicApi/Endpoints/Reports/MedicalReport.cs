using System.Security.Claims;
using AppCore.Interfaces.Repository;
using Domain.Entities.Visits;
using Domain.Enums;
using Infrastructure.Data;
using Infrastructure.Reports;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PublicApi.Endpoints.Addons;
using QuestPDF.Fluent;

namespace PublicApi.Endpoints.Reports;

public class MedicalReport : BaseEndpoint
{
    public override RouteHandlerBuilder Configure(IEndpointRouteBuilder app)
    {
        TypeAdapterConfig<Visit, VisitReportDocument.VisitData>
            .NewConfig()
            .Map(d => d.Titles, s => s.Template.Titles)
            .Map(d => d.Triage, s => s.Triage.Adapt<VisitReportDocument.TriageData>() ?? null)
            .Compile();

        return app.MapGet(Tag.ToLower() + "/medical/{id}", HandleAsync)
            .RequireAuthorization()
            .RequireRoles(UserRole.Medic, UserRole.Client)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithTags(Tag);
    }

    private async Task<IResult> HandleAsync(
        [FromRoute] int id,
        ClaimsPrincipal claims,
        IVisitRepository visitRepo,
        PostgresDbContext db,
        CancellationToken ct
    )
    {
        var (_, error) = await claims.AuthorizePatientAccessAsync(id, db, ct);
        if (error is not null)
            return error;

        var patient = await db
            .Patients.Where(p => p.Id == id)
            .Select(p => new MedicalReportDocument.PatientData(
                p.FirstName,
                p.LastName,
                p.Idnp ?? string.Empty,
                p.Gender,
                p.Birthday,
                p.ContactPhone,
                p.StreetAddress ?? string.Empty,
                p.InsurancePolicy ?? string.Empty
            ))
            .SingleOrDefaultAsync(ct);

        if (patient is null)
            return Problems.BadRequest("Patient not found.");

        var visit = visitRepo.GetByPatientId(id);
        if (!visit.Any())
            return Problems.BadRequest("No visits found for this patient.");

        var pdf = new MedicalReportDocument(
            patient,
            visit.OrderByDescending(e => e.CreatedAt).ProjectToType<VisitReportDocument.VisitData>()
        ).GeneratePdf();

        return TypedResults.File(pdf, contentType: "application/pdf");
    }
}
