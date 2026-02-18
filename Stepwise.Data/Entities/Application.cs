using Stepwise.Common.Entities;
using Stepwise.Common.Enums;

namespace Stepwise.Data.Entities;

public class Application : BaseEntity
{
    public Guid ProcessId { get; set; }
    public ApplicationStatus Status { get; set; }
    public int CurrentStep { get; set; }
    public DateTime? CompletedAt { get; set; }
}