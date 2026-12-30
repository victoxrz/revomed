using System.ComponentModel.DataAnnotations;

namespace Domain.Entities.Users;

public class Medic : StaffProfile
{
    [Required]
    public string Specialty { get; set; } = string.Empty;

    // public string? Bio { get; set; }

    // public string? PhotoUrl { get; set; }

    // public bool? IsPublic { get; set; }
}
