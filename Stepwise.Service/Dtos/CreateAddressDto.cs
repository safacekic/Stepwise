namespace Stepwise.Service.Dtos;

public class CreateAddressDto
{
    public Guid ApplicationId { get; set; }


    public string City { get; set; } = null!;
    public string County { get; set; }= null!;
    public string Neighborhood { get; set; }= null!;
    public string PostalCode { get; set; }= null!;
    public string FullAddress { get; set; }= null!;
}