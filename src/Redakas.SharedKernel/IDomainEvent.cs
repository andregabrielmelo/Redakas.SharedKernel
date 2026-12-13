namespace Redakas.SharedKernel;

/// <summary>
/// Something that happened in the domain, raised by an entity
/// (<see cref="HasDomainEventsBase.RegisterDomainEvent"/>) and dispatched after the change that
/// raised it is saved (<see cref="IDomainEventDispatcher"/>).
/// </summary>
/// <remarks>
/// It depends on no messaging library. A dispatcher that publishes through one, such as
/// Redakas.Mediator's, publishes the events that also implement that library's notification
/// contract, so each event declares it: <c>record UserRegistered(...) : DomainEventBase, INotification;</c>.
/// </remarks>
public interface IDomainEvent
{
    DateTime DateOccurred { get; }
}
