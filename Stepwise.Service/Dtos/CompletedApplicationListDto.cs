namespace Stepwise.Service.Dtos;

public class CompletedApplicationListDto
{
    public Guid ProcessId { get; set; }
    public string? CompanyName { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
}