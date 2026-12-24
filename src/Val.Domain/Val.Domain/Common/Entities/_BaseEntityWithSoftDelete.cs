namespace Val.Domain.Common.Entities;
public abstract class BaseEntityWithSoftDelete<TId> : BaseEntity<TId>
    where TId : notnull, IEquatable<TId>
{
    public bool IsDeleted { get; protected set; }
    public void MarkDeleted() => IsDeleted = true;
    public void Restore() => IsDeleted = false;
}
