using Collectia.AIDD.Application.DTOs;
using Collectia.AIDD.Shared.Common;
using MediatR;

namespace Collectia.AIDD.Application.UseCases.Users.Commands;

/// <summary>
/// Command for admin to update any user's information
/// </summary>
public record UpdateUserCommand(
    Guid UserId,
    string FirstName,
    string LastName
) : IRequest<Result<UserDto>>;
