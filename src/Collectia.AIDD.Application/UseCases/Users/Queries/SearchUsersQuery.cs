using Collectia.AIDD.Application.DTOs;
using Collectia.AIDD.Domain.ValueObjects;
using Collectia.AIDD.Shared.Common;
using MediatR;

namespace Collectia.AIDD.Application.UseCases.Users.Queries;

/// <summary>
/// Query to search users with filters (admin/manager)
/// </summary>
public record SearchUsersQuery(
    string? SearchTerm = null,
    UserRole? Role = null,
    bool? IsActive = null,
    int PageNumber = 1,
    int PageSize = 20
) : IRequest<Result<PagedResult<UserDto>>>;
