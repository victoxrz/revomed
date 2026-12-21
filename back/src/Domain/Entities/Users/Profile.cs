using System.ComponentModel.DataAnnotations;

namespace Domain.Entities.Users;

public class Profile : BaseEntity
{
    /// <summary>
    /// Shared primary key with <c>Account.Id</c>.
    /// </summary>
    public int AccountId { get; set; }

    [Required]
    [StringLength(30, MinimumLength = 1)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(30, MinimumLength = 1)]
    public string LastName { get; set; } = string.Empty;

    private string? _patronymic;

    [StringLength(30)]
    public string? Patronymic
    {
        get => _patronymic;
        set => _patronymic = string.IsNullOrWhiteSpace(value) ? null : value;
    }
}
