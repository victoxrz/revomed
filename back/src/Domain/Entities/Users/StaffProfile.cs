namespace Domain.Entities.Users;

public class StaffProfile : BaseEntity
{
    /// <summary>
    /// Shared primary key with <c>Account.Id</c>.
    /// </summary>
    public int AccountId { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;
}
