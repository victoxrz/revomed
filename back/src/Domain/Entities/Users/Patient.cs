using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Enums;

namespace Domain.Entities.Users;

public class Patient : Profile
{
    // UNIQUE, TODO: try implement custom attribute
    [StringLength(13, MinimumLength = 13)]
    public string Idnp { get; set; } = string.Empty;

    public DateOnly Birthday { get; set; }

    [Column(TypeName = "smallint")]
    public Gender Gender { get; set; }

    [Column(TypeName = "smallint")]
    public BloodType BloodType { get; set; }

    private string? _insurancePolicy;

    [StringLength(30)]
    public string? InsurancePolicy
    {
        get => _insurancePolicy;
        set => _insurancePolicy = string.IsNullOrWhiteSpace(value) ? null : value;
    }

    //TODO: https://www.pollydocs.org/ for retrying if aoam.cnam.gov.md is not available
    public bool? IsInsured { get; set; }

    [StringLength(30)]
    public string Job { get; set; } = string.Empty;

    [StringLength(30)]
    public string StreetAddress { get; set; } = string.Empty;

    [StringLength(30)]
    public string Country { get; set; } = string.Empty;
}
