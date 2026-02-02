using Collectia.AIDD.Application.Common;
using Collectia.AIDD.Application.Interfaces.Repositories;
using Collectia.AIDD.Application.Interfaces.Services;
using Collectia.AIDD.Application.UseCases.Authentication.Commands;
using Collectia.AIDD.Domain.Entities;
using Collectia.AIDD.UnitTests.Helpers;
using FluentAssertions;
using Moq;

namespace Collectia.AIDD.UnitTests.Application.UseCases.Authentication.Commands;

/// <summary>
/// Unit tests for LoginCommandHandler
/// Tests cover login flow, failed attempts, account locking, and token generation
/// </summary>
public class LoginCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IRefreshTokenRepository> _refreshTokenRepositoryMock;
    private readonly Mock<IPasswordHasher> _passwordHasherMock;
    private readonly Mock<ITokenService> _tokenServiceMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly LoginCommandHandler _handler;

    public LoginCommandHandlerTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _refreshTokenRepositoryMock = new Mock<IRefreshTokenRepository>();
        _passwordHasherMock = new Mock<IPasswordHasher>();
        _tokenServiceMock = new Mock<ITokenService>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();

        _handler = new LoginCommandHandler(
            _userRepositoryMock.Object,
            _refreshTokenRepositoryMock.Object,
            _passwordHasherMock.Object,
            _tokenServiceMock.Object,
            _unitOfWorkMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidCredentials_ShouldSucceed()
    {
        // Arrange
        var user = TestDataBuilder.CreateValidUser();
        var command = new LoginCommand
        {
            Email = user.Email.Value,
            Password = "Password123!"
        };

        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync(user.Email.Value, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _passwordHasherMock
            .Setup(x => x.Verify(command.Password, user.PasswordHash.Value))
            .Returns(true);

        _tokenServiceMock
            .Setup(x => x.GenerateAccessToken(user))
            .Returns("access_token");

        _tokenServiceMock
            .Setup(x => x.GenerateRefreshToken())
            .Returns("refresh_token");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.AccessToken.Should().Be("access_token");
        result.Value.RefreshToken.Should().Be("refresh_token");
        result.Value.User.Email.Should().Be(user.Email.Value);
    }

    [Fact]
    public async Task Handle_WithInvalidEmail_ShouldFail()
    {
        // Arrange
        var command = new LoginCommand
        {
            Email = "nonexistent@example.com",
            Password = "Password123!"
        };

        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Invalid credentials");
    }

    [Fact]
    public async Task Handle_WithInvalidPassword_ShouldFail()
    {
        // Arrange
        var user = TestDataBuilder.CreateValidUser();
        var command = new LoginCommand
        {
            Email = user.Email.Value,
            Password = "WrongPassword123!"
        };

        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync(user.Email.Value, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _passwordHasherMock
            .Setup(x => x.Verify(command.Password, user.PasswordHash.Value))
            .Returns(false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Invalid credentials");
    }

    [Fact]
    public async Task Handle_WithLockedAccount_ShouldFail()
    {
        // Arrange
        var user = TestDataBuilder.CreateValidUser();
        
        // Lock the account by recording 5 failed attempts
        for (int i = 0; i < 5; i++)
        {
            user.RecordFailedLogin();
        }

        var command = new LoginCommand
        {
            Email = user.Email.Value,
            Password = "Password123!"
        };

        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync(user.Email.Value, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Account is locked");
    }

    [Fact]
    public async Task Handle_WithInvalidCredentials_ShouldIncrementFailedAttempts()
    {
        // Arrange
        var user = TestDataBuilder.CreateValidUser();
        var initialAttempts = user.FailedLoginAttempts;

        var command = new LoginCommand
        {
            Email = user.Email.Value,
            Password = "WrongPassword"
        };

        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync(user.Email.Value, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _passwordHasherMock
            .Setup(x => x.Verify(command.Password, user.PasswordHash.Value))
            .Returns(false);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        user.FailedLoginAttempts.Should().Be(initialAttempts + 1);
        _userRepositoryMock.Verify(
            x => x.Update(user),
            Times.Once);
        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_AfterFiveFailedAttempts_ShouldLockAccount()
    {
        // Arrange
        var user = TestDataBuilder.CreateValidUser();
        
        // Simulate 4 previous failed attempts
        for (int i = 0; i < 4; i++)
        {
            user.RecordFailedLogin();
        }

        var command = new LoginCommand
        {
            Email = user.Email.Value,
            Password = "WrongPassword"
        };

        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync(user.Email.Value, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _passwordHasherMock
            .Setup(x => x.Verify(command.Password, user.PasswordHash.Value))
            .Returns(false);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        user.IsLocked.Should().BeTrue();
        user.FailedLoginAttempts.Should().Be(5);
    }

    [Fact]
    public async Task Handle_WithValidCredentials_ShouldResetFailedAttempts()
    {
        // Arrange
        var user = TestDataBuilder.CreateValidUser();
        
        // Simulate some previous failed attempts
        user.RecordFailedLogin();
        user.RecordFailedLogin();
        user.RecordFailedLogin();

        var command = new LoginCommand
        {
            Email = user.Email.Value,
            Password = "Password123!"
        };

        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync(user.Email.Value, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _passwordHasherMock
            .Setup(x => x.Verify(command.Password, user.PasswordHash.Value))
            .Returns(true);

        _tokenServiceMock
            .Setup(x => x.GenerateAccessToken(user))
            .Returns("access_token");

        _tokenServiceMock
            .Setup(x => x.GenerateRefreshToken())
            .Returns("refresh_token");

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        user.FailedLoginAttempts.Should().Be(0);
    }

    [Fact]
    public async Task Handle_WithValidCredentials_ShouldGenerateTokens()
    {
        // Arrange
        var user = TestDataBuilder.CreateValidUser();
        var command = new LoginCommand
        {
            Email = user.Email.Value,
            Password = "Password123!"
        };

        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync(user.Email.Value, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _passwordHasherMock
            .Setup(x => x.Verify(command.Password, user.PasswordHash.Value))
            .Returns(true);

        _tokenServiceMock
            .Setup(x => x.GenerateAccessToken(user))
            .Returns("access_token");

        _tokenServiceMock
            .Setup(x => x.GenerateRefreshToken())
            .Returns("refresh_token");

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _tokenServiceMock.Verify(
            x => x.GenerateAccessToken(user),
            Times.Once);

        _tokenServiceMock.Verify(
            x => x.GenerateRefreshToken(),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WithValidCredentials_ShouldSaveRefreshToken()
    {
        // Arrange
        var user = TestDataBuilder.CreateValidUser();
        var command = new LoginCommand
        {
            Email = user.Email.Value,
            Password = "Password123!"
        };

        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync(user.Email.Value, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _passwordHasherMock
            .Setup(x => x.Verify(command.Password, user.PasswordHash.Value))
            .Returns(true);

        _tokenServiceMock
            .Setup(x => x.GenerateAccessToken(user))
            .Returns("access_token");

        _tokenServiceMock
            .Setup(x => x.GenerateRefreshToken())
            .Returns("refresh_token");

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _refreshTokenRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<RefreshToken>(), It.IsAny<CancellationToken>()),
            Times.Once);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WithInvalidEmailFormat_ShouldFail()
    {
        // Arrange
        var command = new LoginCommand
        {
            Email = "invalid-email-format",
            Password = "Password123!"
        };

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Invalid credentials");
    }

    [Fact]
    public async Task Handle_ShouldReturnExpiresIn()
    {
        // Arrange
        var user = TestDataBuilder.CreateValidUser();
        var command = new LoginCommand
        {
            Email = user.Email.Value,
            Password = "Password123!"
        };

        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync(user.Email.Value, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _passwordHasherMock
            .Setup(x => x.Verify(command.Password, user.PasswordHash.Value))
            .Returns(true);

        _tokenServiceMock
            .Setup(x => x.GenerateAccessToken(user))
            .Returns("access_token");

        _tokenServiceMock
            .Setup(x => x.GenerateRefreshToken())
            .Returns("refresh_token");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Value.ExpiresIn.Should().Be(900); // 15 minutes
    }
}
