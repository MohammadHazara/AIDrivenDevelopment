using Collectia.AIDD.Domain.Interfaces;
using Collectia.AIDD.Domain.ValueObjects;

namespace Collectia.AIDD.Domain.Events;

public record UserRoleChangedEvent(
    Guid UserId,
    UserRole OldRole,
    UserRole NewRole,
    Guid PerformedByUserId) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
