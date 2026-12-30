using System.Text.Json.Serialization;

namespace Domain.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum UserRole : ushort
{
    Client = 1,
    Medic = 2,
    Admin = 3,
    Assistant = 4,
}

public static class UserRoleExtensions
{
    public static bool IsStaff(this UserRole role) =>
        role is UserRole.Admin or UserRole.Assistant or UserRole.Medic;
}
