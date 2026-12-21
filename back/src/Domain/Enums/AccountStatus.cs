using System.Text.Json.Serialization;

namespace Domain.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum AccountStatus : ushort
{
    Pending = 0,
    Invited = 1,
    Active = 2,
    Suspended = 3,
}
