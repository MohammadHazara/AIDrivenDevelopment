using Collectia.AIDD.Application.DTOs;
using Collectia.AIDD.Application.Interfaces.Repositories;
using Collectia.AIDD.Shared.Common;
using MediatR;

namespace Collectia.AIDD.Application.UseCases.Users.Queries;

public class GetAllUsersQueryHandler(
    IUserRepository userRepository
) : IRequestHandler<GetAllUsersQuery, Result<PagedResult<UserDto>>>
{
    public async Task<Result<PagedResult<UserDto>>> Handle(
        GetAllUsersQuery request,
        CancellationToken cancellationToken)
    {
        var pagedUsers = await userRepository.GetAllAsync(
            request.PageNumber,
            request.PageSize,
            request.IncludeInactive,
            cancellationToken);

        var userDtos = pagedUsers.Items.Select(user => new UserDto
        {
            Id = user.Id,
            Email = user.Email.Value,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Role = user.Role,
            IsActive = user.IsActive,
            DeactivatedAt = user.DeactivatedAt,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt
        }).ToList();

        var result = new PagedResult<UserDto>(
            userDtos,
            pagedUsers.TotalCount,
            pagedUsers.PageNumber,
            pagedUsers.PageSize);

        return Result<PagedResult<UserDto>>.Success(result);
    }
}
