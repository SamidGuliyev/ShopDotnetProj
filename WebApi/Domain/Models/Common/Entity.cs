namespace WebApi.Domain.Models.Common;

public interface IEntity;

public abstract class Entity : IEntity;

public abstract class Entity<TKey> : Entity
{
    public TKey Id { get; init; } = default!;
}

public interface IAuditable : IEntity
{
    DateTime CreatedAt { get; init; }
    DateTime? LastModified { get; set; }
}

public interface ISoftDeletable : IEntity
{
    bool IsDeleted { get; set; }
    DateTime? DeletedAt { get; set; }
}