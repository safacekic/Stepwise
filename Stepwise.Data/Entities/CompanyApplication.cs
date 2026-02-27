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
    
    // Navigation property kullandık, ilişkiler belirlendi
    public ContactInfo ContactInfo { get; set; } = null!;      // 1:1 
    public CompanyInfo CompanyInfo { get; set; }  = null!;       // 1:1 
    public Address Address { get; set; }       = null!;         // 1:1 
    public ICollection<Partner> Partners { get; set; } = new List<Partner>(); // 1:N 

}