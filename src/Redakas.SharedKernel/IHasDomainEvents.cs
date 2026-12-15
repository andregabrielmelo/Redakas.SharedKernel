namespace Redakas.SharedKernel;

/// <summary>An object that collects domain events until they're dispatched.</summary>
public interface IHasDomainEvents
{
    IReadOnlyCollection<IDomainEvent> DomainEvents { get; }

    void ClearDomainEvents();
}
