namespace Redakas.SharedKernel;

/// <summary>
/// Marks an aggregate root. Repositories constrain their type to it, so they only load and save
/// whole aggregates.
/// </summary>
public interface IAggregateRoot { }
