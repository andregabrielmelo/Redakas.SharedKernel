namespace Redakas.SharedKernel;

/// <summary>
/// Something that happened in the domain, raised by an entity
/// (<see cref="HasDomainEventsBase.RegisterDomainEvent"/>) and dispatched after the change that
/// raised it is saved (<see cref="IDomainEventDispatcher"/>).
/// </summary>
/// <remarks>
/// It's a Mediator <see cref="INotification"/>, so <see cref="MediatorDomainEventDispatcher"/>
/// publishes every event and an <see cref="IDomainEventHandler{T}"/> handles it.
/// </remarks>
public interface IDomainEvent : INotification
{
    DateTime DateOccurred { get; }
}
