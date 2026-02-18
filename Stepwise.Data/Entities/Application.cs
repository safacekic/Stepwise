using Stepwise.Common.Entities;
using Stepwise.Common.Enums;

namespace Stepwise.Data.Entities;
//primary key tipi guiddir. yani Id->Guid
public class Application : BaseEntity<Guid>
{
    public Guid ProcessId { get; set; }
    public ApplicationStatus Status { get; set; }
    public int CurrentStep { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
}