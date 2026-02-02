using Collectia.AIDD.Application.Common;
using Collectia.AIDD.Application.DTOs;
using Collectia.AIDD.Shared.Common;
using Collectia.AIDD.Application.Interfaces.Repositories;
using Collectia.AIDD.Application.Interfaces.Services;
using Collectia.AIDD.Domain.Entities;
using Collectia.AIDD.Domain.ValueObjects;
using MediatR;

namespace Collectia.AIDD.Application.UseCases.Authentication.Commands;

public record RefreshTokenCommand : IRequest<Result<AuthenticationResultDto>>
{
    public string RefreshToken { get; init; } = string.Empty;
}

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, Result<AuthenticationResultDto>>
{
    private readonly IUserRepository _userRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly ITokenService _tokenService;
    private readonly IUnitOfWork _unitOfWork;

    public RefreshTokenCommandHandler(
        IUserRepository userRepository,
        IRefreshTokenRepository refreshTokenRepository,
        ITokenService tokenService,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _tokenService = tokenService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<AuthenticationResultDto>> Handle(
        RefreshTokenCommand request,
        CancellationToken cancellationToken)
    {
        // Get refresh token
        var refreshToken = await _refreshTokenRepository.GetByTokenAsync(request.RefreshToken, cancellationToken);
        if (refreshToken == null)
            return Result<AuthenticationResultDto>.Failure("Invalid refresh token");

        // Validate token
        if (!refreshToken.IsValid)
            return Result<AuthenticationResultDto>.Failure("Refresh token is expired or revoked");

        // Get user
        var user = await _userRepository.GetByIdAsync(refreshToken.UserId, cancellationToken);
        if (user == null)
            return Result<AuthenticationResultDto>.Failure("User not found");

        // Revoke old refresh token
        refreshToken.Revoke();
        _refreshTokenRepository.Update(refreshToken);

        // Generate new tokens
        var newAccessToken = _tokenService.GenerateAccessToken(user);
        var newRefreshToken = _tokenService.GenerateRefreshToken();

        var newRefreshTokenResult = RefreshToken.Create(
            user.Id,
            newRefreshToken,
            DateTime.UtcNow.AddDays(7));

        if (newRefreshTokenResult.IsFailure)
            return Result<AuthenticationResultDto>.Failure(newRefreshTokenResult.Error);

        await _refreshTokenRepository.AddAsync(newRefreshTokenResult.Value, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Return result
        var authResult = new AuthenticationResultDto
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken,
            ExpiresIn = 900, // 15 minutes
            User = new UserDto
            {
                Id = user.Id,
                Email = user.Email.Value,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Role = user.Role
            }
        };

        return Result<AuthenticationResultDto>.Success(authResult);
    }
}
