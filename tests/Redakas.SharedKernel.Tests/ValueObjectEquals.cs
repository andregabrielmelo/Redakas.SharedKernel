namespace Redakas.SharedKernel.Tests;

public class ValueObjectEquals
{
    private sealed class Point(int x, int y) : ValueObject
    {
        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return x;
            yield return y;
        }
    }

    private sealed class OtherPoint(int x, int y) : ValueObject
    {
        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return x;
            yield return y;
        }
    }

    [Fact]
    public void IsEqualWhenEveryComponentIs()
    {
        var a = new Point(1, 2);
        var b = new Point(1, 2);

        a.Equals(b).ShouldBeTrue();
        (a == b).ShouldBeTrue();
        a.GetHashCode().ShouldBe(b.GetHashCode());
    }

    [Fact]
    public void IsNotEqualWhenAComponentDiffers()
    {
        (new Point(1, 2) != new Point(2, 1)).ShouldBeTrue();
    }

    [Fact]
    public void IsNotEqualToAnotherTypeWithTheSameComponents()
    {
        new Point(1, 2).Equals(new OtherPoint(1, 2)).ShouldBeFalse();
    }

    [Fact]
    public void IsNotEqualToNull()
    {
        var point = new Point(1, 2);

        point.Equals(null).ShouldBeFalse();
        (point == null).ShouldBeFalse();
    }
}
