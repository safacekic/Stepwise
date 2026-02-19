using Stepwise.Common.Entities;

namespace Stepwise.Data.Entities;

public class CompanyInfo : BaseEntity<Guid>
{
    public Guid ApplicationId { get; set; }
    public string IdentityNumber { get; set; } = null!;
    public string CompanyName { get; set; } = null!;
    public int YearsInSector { get; set; }
    public string Iban { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string? Website { get; set; }
    
    public CompanyApplication Application { get; set; } = null!;

}