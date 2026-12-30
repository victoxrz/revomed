using Domain.Enums;

namespace Domain.Entities.Users;

public class PatientLink : BaseEntity
{
    public int Id { get; set; }

    public int PatientId { get; set; }

    public int AccountId { get; set; }

    public PatientRelationship Relationship { get; set; }

    public DateTime? EndedAt { get; set; }

    public Patient Patient { get; set; } = null!;

    public bool IsActive => EndedAt == null;

    public void Revoke() => EndedAt = DateTime.UtcNow;
}
