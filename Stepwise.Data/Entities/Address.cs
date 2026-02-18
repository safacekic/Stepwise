using Stepwise.Common.Entities;

namespace Stepwise.Data.Entities;

public class Address : BaseEntity
{
    public Guid ApplicationId { get; set; }

    public string Province { get; set; } = null!;
    public string District { get; set; } = null!;
    public string Neighborhood { get; set; } = null!;
    public string PostalCode { get; set; } = null!;
    public string FullAddress { get; set; } = null!;
}