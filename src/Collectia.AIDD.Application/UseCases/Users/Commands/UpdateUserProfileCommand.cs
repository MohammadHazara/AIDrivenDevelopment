using Collectia.AIDD.Application.DTOs;
using Collectia.AIDD.Shared.Common;
using MediatR;

namespace Collectia.AIDD.Application.UseCases.Users.Commands;

/// <summary>
/// Command to update current user's profile (self-service)
/// </summary>
public record UpdateUserProfileCommand(
    string FirstName,
    string LastName
) : IRequest<Result<UserDto>>;
