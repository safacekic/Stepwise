namespace Stepwise.Common.Entities;

public abstract class BaseEntity<TId>
{
    public TId Id { get; set; } = default!;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
   // public DateTimeOffset? UpdatedAt { get; set; } 
    
    public bool IsActive { get; private set; } = true;
    public DateTimeOffset? DeletedAt { get; private set; } 

    public void SoftDelete()
    {
        if (!IsActive) return;
        
        IsActive = false;
        DeletedAt = DateTimeOffset.UtcNow;
    }
    
    public void Restore()
    {
        if (IsActive) return;
        
        IsActive = true;
        DeletedAt = null;
    }
}