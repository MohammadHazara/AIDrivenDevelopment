using Collectia.AIDD.Shared.Common;
using MediatR;

namespace Collectia.AIDD.Application.UseCases.Users.Commands;

/// <summary>
/// Command for admin to deactivate a user account
/// </summary>
public record DeactivateUserCommand(
    Guid UserId,
    string Reason
) : IRequest<Result>;
