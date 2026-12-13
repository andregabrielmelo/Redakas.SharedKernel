namespace Redakas.SharedKernel;

/// <summary>
/// A value object compared by its components (<see cref="GetEqualityComponents"/>): two are equal
/// when they're the same type and their components are equal, in order. Also ordered by them.
/// </summary>
/// <remarks>
/// Prefer a <c>readonly record struct</c> or a Vogen value object for a single value. Derive from
/// this when a value object has several components and behavior of its own, after
/// <see href="https://enterprisecraftsmanship.com/posts/value-object-better-implementation/">Vladimir Khorikov's implementation</see>.
/// The hash code is cached, so components must never change.
/// </remarks>
[Serializable]
public abstract class ValueObject : IComparable, IComparable<ValueObject>
{
    private int? _cachedHashCode;

    /// <summary>The values that make two instances equal, in a fixed order.</summary>
    protected abstract IEnumerable<object> GetEqualityComponents();

    public override bool Equals(object? obj)
    {
        if (obj is null)
        {
            return false;
        }

        if (GetUnproxiedType(this) != GetUnproxiedType(obj))
        {
            return false;
        }

        var valueObject = (ValueObject)obj;

        return GetEqualityComponents().SequenceEqual(valueObject.GetEqualityComponents());
    }

    public override int GetHashCode()
    {
        if (!_cachedHashCode.HasValue)
        {
            _cachedHashCode = GetEqualityComponents()
                .Aggregate(1, (current, obj) =>
                {
                    unchecked
                    {
                        return (current * 23) + (obj?.GetHashCode() ?? 0);
                    }
                });
        }

        return _cachedHashCode.Value;
    }

    /// <summary>
    /// Orders by type name first, then component by component; a component that isn't
    /// <see cref="IComparable"/> is ordered by its text. <see langword="null"/> sorts first.
    /// </summary>
    public int CompareTo(object? obj)
    {
        if (obj is null)
        {
            return 1;
        }

        var thisType = GetUnproxiedType(this);
        var otherType = GetUnproxiedType(obj);

        if (thisType != otherType)
        {
            return string.Compare(
                thisType.ToString(),
                otherType.ToString(),
                StringComparison.Ordinal
            );
        }

        var other = (ValueObject)obj;

        var components = GetEqualityComponents().ToArray();
        var otherComponents = other.GetEqualityComponents().ToArray();

        for (var i = 0; i < components.Length; i++)
        {
            var comparison = CompareComponents(components[i], otherComponents[i]);
            if (comparison != 0)
            {
                return comparison;
            }
        }

        return 0;
    }

    public int CompareTo(ValueObject? other) => CompareTo(other as object);

    public static bool operator ==(ValueObject? a, ValueObject? b)
    {
        if (a is null && b is null)
        {
            return true;
        }

        if (a is null || b is null)
        {
            return false;
        }

        return a.Equals(b);
    }

    public static bool operator !=(ValueObject? a, ValueObject? b) => !(a == b);

    // Ordering follows CompareTo: by type name first, then component by component.
    public static bool operator <(ValueObject? left, ValueObject? right) =>
        Compare(left, right) < 0;

    public static bool operator <=(ValueObject? left, ValueObject? right) =>
        Compare(left, right) <= 0;

    public static bool operator >(ValueObject? left, ValueObject? right) =>
        Compare(left, right) > 0;

    public static bool operator >=(ValueObject? left, ValueObject? right) =>
        Compare(left, right) >= 0;

    private static int CompareComponents(object? object1, object? object2)
    {
        if (object1 is null && object2 is null)
        {
            return 0;
        }

        if (object1 is null)
        {
            return -1;
        }

        if (object2 is null)
        {
            return 1;
        }

        if (object1 is IComparable comparable1 && object2 is IComparable comparable2)
        {
            return comparable1.CompareTo(comparable2);
        }

        // Neither is IComparable: order by their text, so a < b and b < a are never both true.
        return object1.Equals(object2)
            ? 0
            : string.CompareOrdinal(object1.ToString(), object2.ToString());
    }

    // null sorts first, as Comparer<T>.Default does.
    private static int Compare(ValueObject? left, ValueObject? right) =>
        left is null ? (right is null ? 0 : -1) : left.CompareTo(right);

    // EF Core's and NHibernate's lazy-loading proxies derive from the entity's type; compare the type
    // they stand for.
    internal static Type GetUnproxiedType(object obj)
    {
        ArgumentNullException.ThrowIfNull(obj);

        const string EFCoreProxyPrefix = "Castle.Proxies.";
        const string NHibernateProxyPostfix = "Proxy";

        var type = obj.GetType();
        var typeString = type.ToString();

        if (
            typeString.Contains(EFCoreProxyPrefix, StringComparison.Ordinal)
            || typeString.EndsWith(NHibernateProxyPostfix, StringComparison.Ordinal)
        )
        {
            return type.BaseType!;
        }

        return type;
    }
}
