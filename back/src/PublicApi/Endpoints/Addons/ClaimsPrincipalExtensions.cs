using System.Security.Claims;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace PublicApi.Endpoints.Addons;

public static class ClaimsPrincipalExtensions
{
    // TODO: its not perfect, rethink, maybe access from claims roles
    // i consider Redis a valid source of truth =>
    // improve session management (logout, password change, email change)
    // maybe as a policy or some
    public static async Task<(int userId, IResult? error)> AuthorizePatientAccessAsync(
        this ClaimsPrincipal claims,
        int patientId,
        PostgresDbContext db,
        CancellationToken ct = default
    )
    {
        var userIdClaim = claims.FindFirstValue(ClaimTypes.NameIdentifier);
        var roleClaim = claims.FindFirstValue(ClaimTypes.Role);

        if (userIdClaim is null || !int.TryParse(userIdClaim, out int userId))
            return (0, Problems.Unauthorized());

        if (!Enum.TryParse<UserRole>(roleClaim, out var role))
            return (0, Problems.Unauthorized());

        if (role == UserRole.Client)
        {
            var hasAccess = await db.PatientLinks.AnyAsync(
                link => link.AccountId == userId && link.PatientId == patientId && link.EndedAt == null,
                ct
            );

            if (!hasAccess)
                return (userId, Problems.Forbidden());
        }

        return (userId, null);
    }
}
