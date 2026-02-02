using Collectia.AIDD.Shared.Common;
using MediatR;

namespace Collectia.AIDD.Application.UseCases.Users.Commands;

/// <summary>
/// Command for admin to activate a deactivated user account
/// </summary>
public record ActivateUserCommand(
    Guid UserId
) : IRequest<Result>;
