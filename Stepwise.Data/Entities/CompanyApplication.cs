using Stepwise.Common.Entities;
using Stepwise.Common.Enums;

namespace Stepwise.Data.Entities;
//primary key tipi guiddir. yani Id->Guid
public class CompanyApplication : BaseEntity<Guid>
{
    public Guid ProcessId { get; set; }
    public ApplicationStatus Status { get; set; }
    public int CurrentStep { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
    
    // Navigation properties
    public ContactInfo ContactInfo { get; set; } = null!;      // 1:1 ContactInfo
    public CompanyInfo CompanyInfo { get; set; }  = null!;       // 1:1 CompanyInfo
    public Address Address { get; set; }       = null!;         // 1:1 Address
    public ICollection<Partner> Partners { get; set; } = new List<Partner>(); // 1:N Partner

}