# Redakas.SharedKernel

A small shared kernel for domain models: the base types an aggregate needs, its domain events
published through [Mediator](https://github.com/martinothamar/Mediator), and the
Ardalis.Specification repositories. It depends on `Mediator.Abstractions`,
`Ardalis.Specification` and `Microsoft.Extensions.Logging.Abstractions`.

| Type | Purpose |
|---|---|
| `EntityBase`, `EntityBase<TId>`, `EntityBase<T, TId>` | entities with an `int`, a struct or a strongly typed (Vogen) id, which can raise domain events |
| `IAggregateRoot` | marks an aggregate root; repositories constrain their type to it |
| `ValueObject` | equality and ordering by components, for value objects with several components |
| `DomainException` | base of the exceptions an aggregate throws when a business rule refuses an action, one sealed class per rule |
| `IDomainEvent`, `DomainEventBase` | something that happened in the domain; a Mediator `INotification` |
| `IHasDomainEvents`, `HasDomainEventsBase` | collects an entity's events (`RegisterDomainEvent`) until they're dispatched |
| `IDomainEventDispatcher` | the port the persistence layer calls after a save to dispatch and clear them |
| `MediatorDomainEventDispatcher` | publishes the events through Mediator and clears them; best-effort, a failing handler is logged |
| `IDomainEventHandler<T>` | a handler of one domain event |
| `IRepository<T>`, `IReadRepository<T>` | access to an aggregate, read-write or read-only, over Ardalis.Specification |
| `Optional<T>` | a value that may not have been given at all, unlike one given as `null`: a PATCH's fields, where one left out keeps its value and one given `null` removes it |

Register the dispatcher with Mediator: `services.AddScoped<IDomainEventDispatcher,
MediatorDomainEventDispatcher>();` (Redakas.Mediator's `AddMediatorDomainEventDispatcher()` does
it). Dispatch is best-effort: it runs after the save, so a failing handler can't undo the change.
Work that must happen reliably needs a transactional outbox.

## What's not here, and where it is

| Concern | Where |
|---|---|
| The timestamp and optimistic-lock markers (`IHasTimestamps`, `IHasOptimisticLock`) and the EF Core interceptors that keep them and call the dispatcher | Redakas.EntityFrameworkCore |
| Mediator's logging and caching behaviors, and the dispatcher's registration | Redakas.Mediator |
| Persistence exceptions (unique constraint, concurrency conflict) | each application |
| Results | Redakas.Results |

**Adding a type here needs a reason that holds for every consumer:** more than one project uses
it, and it brings no dependency beyond the three above. Otherwise it belongs in a more specific
package or in the application.

## Upgrading from 1.x

1.x also held the persistence exceptions, and depended on Ardalis.GuardClauses and
Microsoft.Extensions.Logging. 2.0 removes them:

- Keep the persistence exceptions in your application (copy them from 1.x).
- Use Redakas.EntityFrameworkCore for `IHasTimestamps` and `IHasOptimisticLock`.
- `ValueObject` throws `ArgumentNullException` where it used Ardalis.GuardClauses.
- It targets `net10.0` and `net11.0`.
