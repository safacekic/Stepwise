using Stepwise.Common.Entities;

namespace Stepwise.Data.Entities;

public class Partner : BaseEntity<Guid>
{
    public Guid ApplicationId { get; set; }

    public string IdentityNumber { get; set; } = null!;
    public string Name { get; set; } = null!;
    public decimal SharePercentage { get; set; }

    public string Email { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;

   // public bool IsDeleted { get; set; }
    //public DateTimeOffset? DeletedAt { get; set; }
    
    public CompanyApplication Application { get; set; } = null!;

}