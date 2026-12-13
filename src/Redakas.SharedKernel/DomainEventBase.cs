namespace Redakas.SharedKernel;

/// <summary>
/// A base type for domain events, with <see cref="DateOccurred"/> set when it's created. A record,
/// so events can be positional:
/// <c>public sealed record UserRegistered(int UserId, string Email) : DomainEventBase;</c>
/// </summary>
public abstract record DomainEventBase : IDomainEvent
{
    public DateTime DateOccurred { get; protected init; } = DateTime.UtcNow;
}
