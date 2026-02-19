using Stepwise.Common.Entities;

namespace Stepwise.Data.Entities;

public class ContactInfo : BaseEntity<Guid>
{
    public Guid ApplicationId { get; set; }
    public CompanyApplication Application { get; set; } = null!; //Navigation Property

    public string Email { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
}