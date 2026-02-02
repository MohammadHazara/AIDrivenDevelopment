using Collectia.AIDD.Application.Interfaces.Repositories;
using Collectia.AIDD.Application.UseCases.Authentication.Commands;
using Collectia.AIDD.Domain.Entities;
using Collectia.AIDD.UnitTests.Helpers;
using FluentAssertions;
using Moq;

namespace Collectia.AIDD.UnitTests.Application.UseCases.Authentication.Commands;

/// <summary>
/// Unit tests for LogoutCommandHandler
/// Tests cover logout flow, refresh token revocation, and error handling
/// </summary>
public class LogoutCommandHandlerTests
{
    private readonly Mock<IRefreshTokenRepository> _refreshTokenRepositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly LogoutCommandHandler _handler;

    public LogoutCommandHandlerTests()
    {
        _refreshTokenRepositoryMock = new Mock<IRefreshTokenRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();

        _handler = new LogoutCommandHandler(
            _refreshTokenRepositoryMock.Object,
            _unitOfWorkMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidRefreshToken_ShouldRevokeTokenAndSucceed()
    {
        // Arrange
        var user = TestDataBuilder.CreateValidUser();
        var refreshToken = TestDataBuilder.CreateValidRefreshToken(user.Id);
        var command = new LogoutCommand { RefreshToken = refreshToken.Token };

        _refreshTokenRepositoryMock
            .Setup(x => x.GetByTokenAsync(command.RefreshToken, It.IsAny<CancellationToken>()))
            .ReturnsAsync(refreshToken);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        refreshToken.IsRevoked.Should().BeTrue();
        _refreshTokenRepositoryMock.Verify(
            x => x.Update(refreshToken),
            Times.Once);
        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WithInvalidRefreshToken_ShouldFail()
    {
        // Arrange
        var command = new LogoutCommand { RefreshToken = "invalid_token" };

        _refreshTokenRepositoryMock
            .Setup(x => x.GetByTokenAsync(command.RefreshToken, It.IsAny<CancellationToken>()))
            .ReturnsAsync((RefreshToken?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Invalid refresh token");
        _refreshTokenRepositoryMock.Verify(
            x => x.Update(It.IsAny<RefreshToken>()),
            Times.Never);
        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WithAlreadyRevokedToken_ShouldFail()
    {
        // Arrange
        var user = TestDataBuilder.CreateValidUser();
        var refreshToken = TestDataBuilder.CreateValidRefreshToken(user.Id);
        refreshToken.Revoke(); // Already revoked
        
        var command = new LogoutCommand { RefreshToken = refreshToken.Token };

        _refreshTokenRepositoryMock
            .Setup(x => x.GetByTokenAsync(command.RefreshToken, It.IsAny<CancellationToken>()))
            .ReturnsAsync(refreshToken);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Token is already revoked");
        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WithEmptyToken_ShouldFail()
    {
        // Arrange
        var command = new LogoutCommand { RefreshToken = string.Empty };

        _refreshTokenRepositoryMock
            .Setup(x => x.GetByTokenAsync(command.RefreshToken, It.IsAny<CancellationToken>()))
            .ReturnsAsync((RefreshToken?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Invalid refresh token");
    }
}
