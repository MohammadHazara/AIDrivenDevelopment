using Collectia.AIDD.Domain.Interfaces;

namespace Collectia.AIDD.Domain.Events;

public record UserDeactivatedEvent(Guid UserId, string Reason) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
