namespace Redakas.SharedKernel;

/// <summary>
/// The domain refused an action because of a business rule, such as adding to a list that's
/// already full. Derive one sealed exception per rule, so a caller can tell them apart by type.
/// Let the message say what was refused in words a user can read: the application decides how to
/// answer it. For a programming error, throw an <see cref="ArgumentException"/> or an
/// <see cref="InvalidOperationException"/> instead.
/// </summary>
public abstract class DomainException : Exception
{
    protected DomainException(string message)
        : base(message) { }

    protected DomainException(string message, Exception innerException)
        : base(message, innerException) { }
}
