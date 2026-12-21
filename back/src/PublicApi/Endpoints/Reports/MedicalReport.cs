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
            .RequireRoles(UserRole.Medic, UserRole.Patient)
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
        var (_, error) = claims.AuthorizeSelfAccess(id, [UserRole.Patient]);
        if (error is not null)
            return error;

        var patient = await db
            .Patients.Where(p => p.AccountId == id)
            .Join(
                db.Users,
                patient => patient.AccountId,
                account => account.Id,
                (patient, account) =>
                    new MedicalReportDocument.PatientData(
                        patient.FirstName,
                        patient.LastName,
                        patient.Idnp,
                        patient.Gender,
                        patient.Birthday,
                        account.PhoneNumber ?? "",
                        patient.StreetAddress,
                        patient.Job,
                        patient.InsurancePolicy
                    )
            )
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
