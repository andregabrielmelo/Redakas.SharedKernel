namespace Redakas.SharedKernel.Tests;

public class HasDomainEventsBaseRegisterDomainEvent
{
    private sealed record Renamed(string Name) : DomainEventBase;

    private sealed class Shopper : EntityBase, IAggregateRoot
    {
        public void Rename(string name) => RegisterDomainEvent(new Renamed(name));
    }

    [Fact]
    public void KeepsEventsInTheOrderTheyWereRaisedUntilCleared()
    {
        var shopper = new Shopper();

        shopper.Rename("Ada");
        shopper.Rename("Grace");

        shopper.DomainEvents.Cast<Renamed>().Select(e => e.Name).ShouldBe(["Ada", "Grace"]);
        shopper.ClearDomainEvents();
        shopper.DomainEvents.ShouldBeEmpty();
    }

    [Fact]
    public void StampsWhenTheEventOccurred()
    {
        var before = DateTime.UtcNow;

        var renamed = new Renamed("Ada");

        renamed.DateOccurred.ShouldBeInRange(before, DateTime.UtcNow);
    }
}
