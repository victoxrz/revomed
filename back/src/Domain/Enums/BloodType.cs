using System.Text.Json.Serialization;

namespace Domain.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum BloodType : ushort
{
    [JsonStringEnumMemberName("A+")]
    Apl = 1,

    [JsonStringEnumMemberName("A-")]
    Amin = 2,

    [JsonStringEnumMemberName("B+")]
    Bpl = 3,

    [JsonStringEnumMemberName("B-")]
    Bmin = 4,

    [JsonStringEnumMemberName("AB+")]
    ABpl = 5,

    [JsonStringEnumMemberName("AB-")]
    ABmin = 6,

    [JsonStringEnumMemberName("O+")]
    Opl = 7,

    [JsonStringEnumMemberName("O-")]
    Omin = 8,
}
