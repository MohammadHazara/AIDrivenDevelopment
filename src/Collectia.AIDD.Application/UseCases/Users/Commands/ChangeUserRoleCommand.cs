using Collectia.AIDD.Domain.ValueObjects;
using Collectia.AIDD.Shared.Common;
using MediatR;

namespace Collectia.AIDD.Application.UseCases.Users.Commands;

/// <summary>
/// Command for admin to change a user's role
/// </summary>
public record ChangeUserRoleCommand(
    Guid UserId,
    UserRole NewRole
) : IRequest<Result>;
