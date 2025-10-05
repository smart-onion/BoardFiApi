using BoardFi.Core.Interfaces;

namespace BoardFi.Core.DomainEvents;

public sealed record AccountPasswordChangedDomainEvent(Guid AccountId) : IDomainEvent;
