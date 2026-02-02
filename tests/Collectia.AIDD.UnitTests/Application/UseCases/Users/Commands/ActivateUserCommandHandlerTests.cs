using Collectia.AIDD.Application.Interfaces.Repositories;
using Collectia.AIDD.Application.UseCases.Users.Commands;
using Collectia.AIDD.UnitTests.Helpers;
using FluentAssertions;
using Moq;

namespace Collectia.AIDD.UnitTests.Application.UseCases.Users.Commands;

/// <summary>
/// Unit tests for ActivateUserCommandHandler
/// Tests cover user activation flow and validation
/// </summary>
public class ActivateUserCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly ActivateUserCommandHandler _handler;

    public ActivateUserCommandHandlerTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();

        _handler = new ActivateUserCommandHandler(
            _userRepositoryMock.Object,
            _unitOfWorkMock.Object);
    }

    [Fact]
    public async Task Handle_WithDeactivatedUser_ShouldActivate()
    {
        // Arrange
        var user = TestDataBuilder.CreateValidUser();
        user.Deactivate("Test deactivation", isLastAdmin: false);
        var command = new ActivateUserCommand(user.Id);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        user.IsActive.Should().BeTrue();
        user.DeactivatedAt.Should().BeNull();
        user.DeactivationReason.Should().BeNull();
        _userRepositoryMock.Verify(
            x => x.Update(user),
            Times.Once);
        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenUserNotFound_ShouldFail()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var command = new ActivateUserCommand(userId);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("User not found");
        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WithAlreadyActiveUser_ShouldFail()
    {
        // Arrange
        var user = TestDataBuilder.CreateValidUser(); // User is active by default
        var command = new ActivateUserCommand(user.Id);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("User is already active");
        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldClearDeactivationInfo()
    {
        // Arrange
        var user = TestDataBuilder.CreateValidUser();
        user.Deactivate("Test reason", isLastAdmin: false);
        
        var deactivationReason = user.DeactivationReason;
        var deactivatedAt = user.DeactivatedAt;
        
        var command = new ActivateUserCommand(user.Id);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        user.DeactivationReason.Should().BeNull();
        user.DeactivatedAt.Should().BeNull();
        
        // Verify it was actually deactivated before
        deactivationReason.Should().NotBeNull();
        deactivatedAt.Should().NotBeNull();
    }
}
