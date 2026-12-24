namespace Val.Domain.Common.Entities;

public abstract class BaseEntity
{

}

public abstract class BaseEntity<TId> : BaseEntity
    where TId : notnull, IEquatable<TId>
{
    public TId Id { get; protected init; }

    protected BaseEntity() { }

    protected BaseEntity(TId id)
    {
        Id = id;
    }

    #region Equality

    protected bool IsTransient => EqualityComparer<TId>.Default.Equals(Id, default!);

    public override bool Equals(object? obj)
    {
        if (obj is null || obj is not BaseEntity<TId> other)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        if (GetType() != other.GetType())
            return false;

        if (IsTransient || other.IsTransient)
            return false;

        return EqualityComparer<TId>.Default.Equals(Id, other.Id);
    }

    public override int GetHashCode()
    {
        return GetType().GetHashCode();
    }

    public static bool operator ==(BaseEntity<TId>? left, BaseEntity<TId>? right)
    {
        if (left is null) return right is null;
        return left.Equals(right);
    }

    public static bool operator !=(BaseEntity<TId>? left, BaseEntity<TId>? right) => !(left == right);

    #endregion
}
