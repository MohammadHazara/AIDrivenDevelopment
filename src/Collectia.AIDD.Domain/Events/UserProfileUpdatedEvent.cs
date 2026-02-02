using Collectia.AIDD.Domain.Interfaces;

namespace Collectia.AIDD.Domain.Events;

public record UserProfileUpdatedEvent(Guid UserId) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
