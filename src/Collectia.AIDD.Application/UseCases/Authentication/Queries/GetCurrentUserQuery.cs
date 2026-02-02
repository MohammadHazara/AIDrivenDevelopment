using Collectia.AIDD.Application.DTOs;
using Collectia.AIDD.Application.Interfaces.Repositories;
using Collectia.AIDD.Domain.ValueObjects;
using Collectia.AIDD.Shared.Common;
using MediatR;

namespace Collectia.AIDD.Application.UseCases.Authentication.Queries;

public record GetCurrentUserQuery : IRequest<Result<UserDto>>
{
    public Guid UserId { get; init; }
}

public class GetCurrentUserQueryHandler : IRequestHandler<GetCurrentUserQuery, Result<UserDto>>
{
    private readonly IUserRepository _userRepository;

    public GetCurrentUserQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Result<UserDto>> Handle(
        GetCurrentUserQuery request,
        CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user == null)
            return Result<UserDto>.Failure("User not found");

        var userDto = new UserDto
        {
            Id = user.Id,
            Email = user.Email.Value,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Role = user.Role
        };

        return Result<UserDto>.Success(userDto);
    }
}
