using Collectia.AIDD.Application.DTOs;
using Collectia.AIDD.Shared.Common;
using MediatR;

namespace Collectia.AIDD.Application.UseCases.Users.Queries;

/// <summary>
/// Query to get a specific user by ID (admin)
/// </summary>
public record GetUserByIdQuery(
    Guid UserId
) : IRequest<Result<UserDto>>;
