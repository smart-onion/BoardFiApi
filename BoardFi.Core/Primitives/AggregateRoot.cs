using BoardFi.Core.Interfaces;

namespace BoardFi.Core.Primitives;

public abstract class AggregateRoot: Entity
{
    private readonly List<IDomainEvent> _domainEvents = new();

    protected void RaiseDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }
}