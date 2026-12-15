namespace Redakas.SharedKernel;

/// <summary>An entity with an <see cref="int"/> id, which can raise domain events.</summary>
public abstract class EntityBase : HasDomainEventsBase
{
    public int Id { get; set; }
}

/// <summary>An entity with a struct id, such as a <see cref="Guid"/>.</summary>
/// <typeparam name="TId">The id's type.</typeparam>
public abstract class EntityBase<TId> : HasDomainEventsBase
    where TId : struct, IEquatable<TId>
{
    public TId Id { get; set; }
}

/// <summary>
/// An entity with a strongly typed id, such as one Vogen generates: the id can be any type.
/// </summary>
/// <typeparam name="T">The entity itself.</typeparam>
/// <typeparam name="TId">The id's type.</typeparam>
public abstract class EntityBase<T, TId> : HasDomainEventsBase
    where T : EntityBase<T, TId>
{
    public TId Id { get; set; } = default!;
}
