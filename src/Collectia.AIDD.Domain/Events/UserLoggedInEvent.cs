using Collectia.AIDD.Domain.Interfaces;

namespace Collectia.AIDD.Domain.Events;

public class UserLoggedInEvent : IDomainEvent
{
    public Guid EventId { get; }
    public DateTime OccurredOn { get; }
    public Guid UserId { get; }

    public UserLoggedInEvent(Guid userId)
    {
        EventId = Guid.NewGuid();
        OccurredOn = DateTime.UtcNow;
        UserId = userId;
    }
}
