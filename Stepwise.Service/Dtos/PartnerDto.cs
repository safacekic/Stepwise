namespace Stepwise.Service.Dtos;

public class PartnerDto
{
    public Guid Id { get; set; }
    public string IdentityNumber { get; set; } = null!;
    public string Name { get; set; } = null!;
    public decimal SharePercentage { get; set; }
    public string Email { get; set; }= null!;
    public string PhoneNumber { get; set; }= null!;
    
}