namespace Stepwise.Service.Dtos;

public class CompanyInfoDto
{
    public string IdentityNumber { get; set; } = null!;
    public string CompanyName { get; set; } = null!;
    public int YearsInSector { get; set; }
    public string Iban { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string? Website { get; set; } //opsiyonel olacak. Gönderilmediğinde null dönsün
}