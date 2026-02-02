using Collectia.AIDD.Application.DTOs;
using Collectia.AIDD.Shared.Common;
using MediatR;

namespace Collectia.AIDD.Application.UseCases.Users.Queries;

/// <summary>
/// Query to get all users with pagination (admin/manager)
/// </summary>
public record GetAllUsersQuery(
    int PageNumber = 1,
    int PageSize = 20,
    bool IncludeInactive = false
) : IRequest<Result<PagedResult<UserDto>>>;
