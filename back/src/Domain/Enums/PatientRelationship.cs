using System.Text.Json.Serialization;

namespace Domain.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum PatientRelationship : ushort
{
    Self = 1,
    Parent = 2,
}
