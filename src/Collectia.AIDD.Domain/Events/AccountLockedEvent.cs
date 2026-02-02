using Collectia.AIDD.Domain.Interfaces;

namespace Collectia.AIDD.Domain.Events;

public class AccountLockedEvent : IDomainEvent
{
    public Guid EventId { get; }
    public DateTime OccurredOn { get; }
    public Guid UserId { get; }
    public DateTime LockedUntil { get; }

    public AccountLockedEvent(Guid userId, DateTime lockedUntil)
    {
        EventId = Guid.NewGuid();
        OccurredOn = DateTime.UtcNow;
        UserId = userId;
        LockedUntil = lockedUntil;
    }
}
