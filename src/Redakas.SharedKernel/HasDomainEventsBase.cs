using System.ComponentModel.DataAnnotations.Schema;

namespace Redakas.SharedKernel;

/// <summary>Collects the domain events an entity raises, until they're dispatched and cleared.</summary>
public abstract class HasDomainEventsBase : IHasDomainEvents
{
    private readonly List<IDomainEvent> _domainEvents = [];

    [NotMapped]
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    /// <summary>Raises <paramref name="domainEvent"/>: it's dispatched after the next successful save.</summary>
    protected void RegisterDomainEvent(DomainEventBase domainEvent) =>
        _domainEvents.Add(domainEvent);

    public void ClearDomainEvents() => _domainEvents.Clear();
}
