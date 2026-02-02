using Collectia.AIDD.Application.Common;
using Collectia.AIDD.Application.DTOs;
using Collectia.AIDD.Shared.Common;
using Collectia.AIDD.Application.Interfaces.Repositories;
using Collectia.AIDD.Application.Interfaces.Services;
using Collectia.AIDD.Domain.Entities;
using Collectia.AIDD.Domain.ValueObjects;
using MediatR;

namespace Collectia.AIDD.Application.UseCases.Authentication.Commands;

public record RegisterUserCommand : IRequest<Result<AuthenticationResultDto>>
{
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public UserRole Role { get; init; } = UserRole.User;
}

public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, Result<AuthenticationResultDto>>
{
    private readonly IUserRepository _userRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterUserCommandHandler(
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
        RegisterUserCommand request,
        CancellationToken cancellationToken)
    {
        // Validate email
        var emailResult = Email.Create(request.Email);
        if (emailResult.IsFailure)
            return Result<AuthenticationResultDto>.Failure(emailResult.Error);

        // Check if email already exists
        var emailExists = await _userRepository.ExistsByEmailAsync(emailResult.Value.Value, cancellationToken);
        if (emailExists)
            return Result<AuthenticationResultDto>.Failure("Email is already registered");

        // Hash password
        var hashedPassword = HashedPassword.Create(_passwordHasher.Hash(request.Password));

        // Create user
        var userResult = User.Create(
            emailResult.Value,
            hashedPassword,
            request.FirstName,
            request.LastName,
            request.Role);

        if (userResult.IsFailure)
            return Result<AuthenticationResultDto>.Failure(userResult.Error);

        var user = userResult.Value;

        // Save user
        await _userRepository.AddAsync(user, cancellationToken);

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
