using Collectia.AIDD.Application.Interfaces.Repositories;
using Collectia.AIDD.Application.Interfaces.Services;
using Collectia.AIDD.Application.UseCases.Authentication.Commands;
using Collectia.AIDD.Domain.Entities;
using Collectia.AIDD.UnitTests.Helpers;
using FluentAssertions;
using Moq;

namespace Collectia.AIDD.UnitTests.Application.UseCases.Authentication.Commands;

/// <summary>
/// Unit tests for RefreshTokenCommandHandler
/// Tests cover token refresh flow, validation, and error scenarios
/// </summary>
public class RefreshTokenCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IRefreshTokenRepository> _refreshTokenRepositoryMock;
    private readonly Mock<ITokenService> _tokenServiceMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly RefreshTokenCommandHandler _handler;

    public RefreshTokenCommandHandlerTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _refreshTokenRepositoryMock = new Mock<IRefreshTokenRepository>();
        _tokenServiceMock = new Mock<ITokenService>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();

        _handler = new RefreshTokenCommandHandler(
            _userRepositoryMock.Object,
            _refreshTokenRepositoryMock.Object,
            _tokenServiceMock.Object,
            _unitOfWorkMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidRefreshToken_ShouldGenerateNewTokens()
    {
        // Arrange
        var user = TestDataBuilder.CreateValidUser();
        var oldRefreshToken = TestDataBuilder.CreateValidRefreshToken(user.Id);
        var command = new RefreshTokenCommand { RefreshToken = oldRefreshToken.Token };

        _refreshTokenRepositoryMock
            .Setup(x => x.GetByTokenAsync(command.RefreshToken, It.IsAny<CancellationToken>()))
            .ReturnsAsync(oldRefreshToken);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _tokenServiceMock
            .Setup(x => x.GenerateAccessToken(user))
            .Returns("new_access_token");

        _tokenServiceMock
            .Setup(x => x.GenerateRefreshToken())
            .Returns("new_refresh_token");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.AccessToken.Should().Be("new_access_token");
        result.Value.RefreshToken.Should().Be("new_refresh_token");
        result.Value.User.Email.Should().Be(user.Email.Value);
        
        // Verify old token was revoked
        oldRefreshToken.IsRevoked.Should().BeTrue();
        _refreshTokenRepositoryMock.Verify(
            x => x.Update(oldRefreshToken),
            Times.Once);

        // Verify new token was created
        _refreshTokenRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<RefreshToken>(), It.IsAny<CancellationToken>()),
            Times.Once);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WithInvalidRefreshToken_ShouldFail()
    {
        // Arrange
        var command = new RefreshTokenCommand { RefreshToken = "invalid_token" };

        _refreshTokenRepositoryMock
            .Setup(x => x.GetByTokenAsync(command.RefreshToken, It.IsAny<CancellationToken>()))
            .ReturnsAsync((RefreshToken?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Invalid refresh token");
        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WithExpiredRefreshToken_ShouldFail()
    {
        // Arrange
        var user = TestDataBuilder.CreateValidUser();
        var expiredToken = TestDataBuilder.CreateExpiredRefreshToken(user.Id);
        var command = new RefreshTokenCommand { RefreshToken = expiredToken.Token };

        _refreshTokenRepositoryMock
            .Setup(x => x.GetByTokenAsync(command.RefreshToken, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expiredToken);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Refresh token is expired or revoked");
    }

    [Fact]
    public async Task Handle_WithRevokedRefreshToken_ShouldFail()
    {
        // Arrange
        var user = TestDataBuilder.CreateValidUser();
        var revokedToken = TestDataBuilder.CreateValidRefreshToken(user.Id);
        revokedToken.Revoke();
        var command = new RefreshTokenCommand { RefreshToken = revokedToken.Token };

        _refreshTokenRepositoryMock
            .Setup(x => x.GetByTokenAsync(command.RefreshToken, It.IsAny<CancellationToken>()))
            .ReturnsAsync(revokedToken);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Refresh token is expired or revoked");
    }

    [Fact]
    public async Task Handle_WhenUserNotFound_ShouldFail()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var refreshToken = TestDataBuilder.CreateValidRefreshToken(userId);
        var command = new RefreshTokenCommand { RefreshToken = refreshToken.Token };

        _refreshTokenRepositoryMock
            .Setup(x => x.GetByTokenAsync(command.RefreshToken, It.IsAny<CancellationToken>()))
            .ReturnsAsync(refreshToken);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("User not found");
    }

    [Fact]
    public async Task Handle_ShouldRevokeOldTokenBeforeCreatingNew()
    {
        // Arrange
        var user = TestDataBuilder.CreateValidUser();
        var oldRefreshToken = TestDataBuilder.CreateValidRefreshToken(user.Id);
        var command = new RefreshTokenCommand { RefreshToken = oldRefreshToken.Token };

        var wasRevoked = false;
        _refreshTokenRepositoryMock
            .Setup(x => x.GetByTokenAsync(command.RefreshToken, It.IsAny<CancellationToken>()))
            .ReturnsAsync(oldRefreshToken);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _refreshTokenRepositoryMock
            .Setup(x => x.Update(It.IsAny<RefreshToken>()))
            .Callback<RefreshToken>(token => wasRevoked = token.IsRevoked);

        _tokenServiceMock
            .Setup(x => x.GenerateAccessToken(user))
            .Returns("new_access_token");

        _tokenServiceMock
            .Setup(x => x.GenerateRefreshToken())
            .Returns("new_refresh_token");

        _refreshTokenRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<RefreshToken>(), It.IsAny<CancellationToken>()))
            .Callback(() => wasRevoked.Should().BeTrue("Old token should be revoked before creating new one"));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
    }
}
