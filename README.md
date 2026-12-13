# Redakas.SharedKernel

A deliberately small shared kernel for domain models, with **no package dependencies**. A project
that only wants `ValueObject` gets no messaging library, ORM or repository abstraction with it.

| Type | Purpose |
|---|---|
| `EntityBase`, `EntityBase<TId>`, `EntityBase<T, TId>` | entities with an `int`, a struct or a strongly typed (Vogen) id, which can raise domain events |
| `IAggregateRoot` | marks an aggregate root; repositories constrain their type to it |
| `ValueObject` | equality and ordering by components, for value objects with several components |
| `IDomainEvent`, `DomainEventBase` | something that happened in the domain |
| `IHasDomainEvents`, `HasDomainEventsBase` | collects an entity's events (`RegisterDomainEvent`) until they're dispatched |
| `IDomainEventDispatcher` | the port the persistence layer calls after a save to dispatch and clear them |

## What's not here, and where it is

| Concern | Where |
|---|---|
| Dispatching events with Mediator (`MediatorDomainEventDispatcher`, `IDomainEventHandler<T>`) | Redakas.Mediator |
| The timestamp and optimistic-lock markers (`IHasTimestamps`, `IHasOptimisticLock`) and the EF Core interceptors that keep them and call the dispatcher | Redakas.EntityFrameworkCore |
| Repositories (`IRepository<T>` over Ardalis.Specification) | each application: that dependency should be explicit there |
| Persistence exceptions (unique constraint, concurrency conflict) | each application |
| Results | Redakas.Results |

`IDomainEvent` doesn't extend Mediator's `INotification`. An application that publishes through
Mediator declares it on each event: `record UserRegistered(...) : DomainEventBase, INotification;`.

**Adding a type here needs a reason that holds for every consumer:** it has no dependencies, and
more than one project uses it. Otherwise it belongs in a more specific package or in the
application.

## Upgrading from 1.x

1.x also held the Mediator dispatcher, `IDomainEventHandler<T>`, the Ardalis.Specification
repositories and the persistence exceptions, and depended on four packages. 2.0 removes them:

- `IDomainEvent` no longer extends `INotification`: add it to your events.
- Use Redakas.Mediator for `MediatorDomainEventDispatcher` and `IDomainEventHandler<T>`.
- Keep `IRepository<T>`, `IReadRepository<T>` and the persistence exceptions in your application
  (copy them from 1.x).
- `ValueObject` throws `ArgumentNullException` where it used Ardalis.GuardClauses.
