using System.Text.Json.Serialization;

namespace Domain.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum Gender : ushort
    {
        Male = 1,
        Female = 2,
        Other = 3,
    }
}
