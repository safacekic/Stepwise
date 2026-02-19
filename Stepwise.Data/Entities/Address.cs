using Stepwise.Common.Entities;

namespace Stepwise.Data.Entities;

public class Address : BaseEntity<Guid>
{
    public Guid ApplicationId { get; set; }

    public string City { get; set; } = null!; //City
    public string County { get; set; } = null!; //county
    public string Neighborhood { get; set; } = null!;
    public string PostalCode { get; set; } = null!;
    public string FullAddress { get; set; } = null!;
    
    public CompanyApplication Application { get; set; } = null!;

}