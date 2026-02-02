using Collectia.AIDD.Application.Common;
using Collectia.AIDD.Application.DTOs;
using Collectia.AIDD.Shared.Common;
using Collectia.AIDD.Application.Interfaces.Repositories;
using Collectia.AIDD.Application.Interfaces.Services;
using Collectia.AIDD.Domain.Entities;
using Collectia.AIDD.Domain.ValueObjects;
using MediatR;

namespace Collectia.AIDD.Application.UseCases.Authentication.Commands;

public record LoginCommand : IRequest<Result<AuthenticationResultDto>>
{
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
}

public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<AuthenticationResultDto>>
{
    private readonly IUserRepository _userRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IUnitOfWork _unitOfWork;

    public LoginCommandHandler(
        IUserRepository userRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<AuthenticationResultDto>> Handle(
        LoginCommand request,
        CancellationToken cancellationToken)
    {
        // Validate email format
        var emailResult = Email.Create(request.Email);
        if (emailResult.IsFailure)
            return Result<AuthenticationResultDto>.Failure("Invalid credentials");

        // Get user
        var user = await _userRepository.GetByEmailAsync(emailResult.Value.Value, cancellationToken);
        if (user == null)
            return Result<AuthenticationResultDto>.Failure("Invalid credentials");

        // Check if account is currently locked (time-based)
        if (user.IsCurrentlyLocked)
            return Result<AuthenticationResultDto>.Failure("Account is locked due to multiple failed login attempts. Please try again later.");

        // Verify password
        if (!_passwordHasher.Verify(request.Password, user.PasswordHash.Value))
        {
            user.RecordFailedLogin();
            _userRepository.Update(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result<AuthenticationResultDto>.Failure("Invalid credentials");
        }

        // Reset failed attempts on successful login
        user.ResetFailedLoginAttempts();
        _userRepository.Update(user);

        // Generate tokens
        var accessToken = _tokenService.GenerateAccessToken(user);
        var refreshToken = _tokenService.GenerateRefreshToken();

        var refreshTokenResult = RefreshToken.Create(
            user.Id,
            refreshToken,
            DateTime.UtcNow.AddDays(7));

        if (refreshTokenResult.IsFailure)
            return Result<AuthenticationResultDto>.Failure(refreshTokenResult.Error);

        await _refreshTokenRepository.AddAsync(refreshTokenResult.Value, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Return result
        var authResult = new AuthenticationResultDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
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
