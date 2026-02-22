namespace Stepwise.Service.Dtos;

public class ApplicationDetailDto
{
    public Guid ProcessId { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }

    public ContactDetailDto? Contact { get; set; }
    public CompanyDetailDto? Company { get; set; }
    public AddressDetailDto? Address { get; set; }
}

public class ContactDetailDto
{
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
}

public class CompanyDetailDto
{
    public string? CompanyName { get; set; }
    public string? Iban { get; set; }
}

public class AddressDetailDto
{
    public string? City { get; set; }
    public string? County { get; set; }
    public string? FullAddress { get; set; }
}