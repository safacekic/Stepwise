using Stepwise.Common.Entities;

namespace Stepwise.Data.Entities;

public class ContactInfo : BaseEntity<Guid>
{
    public Guid ApplicationId { get; set; }
    public string Email { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
}