using Collectia.AIDD.Domain.Interfaces;

namespace Collectia.AIDD.Domain.Events;

public record UserActivatedEvent(Guid UserId) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
