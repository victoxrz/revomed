using System.Security.Claims;
using Domain.Enums;

namespace PublicApi.Endpoints.Addons;

public static class ClaimsPrincipalExtensions
{
    // TODO: its not perfect, rethink, maybe access from claims roles
    // i consider Redis a valid source of truth =>
    // improve session management (logout, password change, email change)
    // maybe as a policy or some
    public static (int userId, IResult? error) AuthorizeSelfAccess(
        this ClaimsPrincipal claims,
        int requestedUserId,
        UserRole[] requiredRoles
    )
    {
        var userIdClaim = claims.FindFirstValue(ClaimTypes.NameIdentifier);
        var roleClaim = claims.FindFirstValue(ClaimTypes.Role);

        if (userIdClaim is null || !int.TryParse(userIdClaim, out int userId))
            return (0, Problems.Unauthorized());

        if (!Enum.TryParse<UserRole>(roleClaim, out var role))
            return (0, Problems.Unauthorized());

        if (requiredRoles.Contains(role) && userId != requestedUserId)
            return (0, Problems.Forbidden());

        return (userId, null);
    }
}
