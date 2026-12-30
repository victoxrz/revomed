using Domain.Enums;

namespace Domain.Entities.Users;

public class Patient : BaseEntity
{
    private string _firstName = string.Empty;
    private string _lastName = string.Empty;
    private string _contactPhone = string.Empty;
    private string? _contactEmail;
    private string? _idnp;
    private string? _insurancePolicy;
    private string? _streetAddress;
    private string? _country;

    public int Id { get; set; }

    public string FirstName
    {
        get => _firstName;
        set => _firstName = NormalizeRequired(value);
    }

    public string LastName
    {
        get => _lastName;
        set => _lastName = NormalizeRequired(value);
    }

    public DateOnly Birthday { get; set; }

    public Gender Gender { get; set; }

    public string ContactPhone
    {
        get => _contactPhone;
        set => _contactPhone = NormalizeRequired(value);
    }

    public string? ContactEmail
    {
        get => _contactEmail;
        set => _contactEmail = NormalizeOptional(value);
    }

    /// <summary>
    /// Optional national personal identification number (13 digits).
    /// Uniqueness is enforced by a filtered unique index.
    /// </summary>
    public string? Idnp
    {
        get => _idnp;
        set => _idnp = NormalizeOptional(value);
    }

    public BloodType? BloodType { get; set; }

    public string? InsurancePolicy
    {
        get => _insurancePolicy;
        set => _insurancePolicy = NormalizeOptional(value);
    }

    public bool? IsInsured { get; set; }

    public string? StreetAddress
    {
        get => _streetAddress;
        set => _streetAddress = NormalizeOptional(value);
    }

    /// <summary>
    /// ISO 3166-1 alpha-2 country code.
    /// </summary>
    public string? Country
    {
        get => _country;
        set => _country = NormalizeOptional(value);
    }

    private static string NormalizeRequired(string? value) => value?.Trim() ?? string.Empty;

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
