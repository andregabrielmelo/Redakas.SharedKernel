namespace Redakas.SharedKernel;

/// <summary>
/// Dispatches the domain events of the given entities and clears them: the port the persistence
/// layer calls after a save (Redakas.EntityFrameworkCore's event dispatch interceptor).
/// Redakas.Mediator implements it with Mediator; an application that dispatches another way
/// registers its own implementation.
/// </summary>
public interface IDomainEventDispatcher
{
    Task DispatchAndClearEvents(IEnumerable<IHasDomainEvents> entitiesWithEvents);
}
