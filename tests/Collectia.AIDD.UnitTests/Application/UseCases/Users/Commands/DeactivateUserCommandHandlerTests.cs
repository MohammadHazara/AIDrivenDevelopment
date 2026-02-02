using Collectia.AIDD.Application.Interfaces.Repositories;
using Collectia.AIDD.Application.UseCases.Users.Commands;
using Collectia.AIDD.Domain.ValueObjects;
using Collectia.AIDD.UnitTests.Helpers;
using FluentAssertions;
using Moq;

namespace Collectia.AIDD.UnitTests.Application.UseCases.Users.Commands;

/// <summary>
/// Unit tests for DeactivateUserCommandHandler
/// Tests cover user deactivation flow, admin protection, and validation
/// </summary>
public class DeactivateUserCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly DeactivateUserCommandHandler _handler;

    public DeactivateUserCommandHandlerTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();

        _handler = new DeactivateUserCommandHandler(
            _userRepositoryMock.Object,
            _unitOfWorkMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidUser_ShouldDeactivateUser()
    {
        // Arrange
        var user = TestDataBuilder.CreateValidUser();
        var command = new DeactivateUserCommand(user.Id, "No longer needed");

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _userRepositoryMock
            .Setup(x => x.CountActiveAdminsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(2);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        user.IsActive.Should().BeFalse();
        user.DeactivationReason.Should().Be("No longer needed");
        user.DeactivatedAt.Should().NotBeNull();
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
        var command = new DeactivateUserCommand(userId, "Test reason");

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
    public async Task Handle_WhenDeactivatingLastAdmin_ShouldFail()
    {
        // Arrange
        var admin = TestDataBuilder.CreateValidUser(role: UserRole.Admin);
        var command = new DeactivateUserCommand(admin.Id, "Test reason");

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(admin.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(admin);

        _userRepositoryMock
            .Setup(x => x.CountActiveAdminsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1); // Only one admin

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("last admin");
        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WhenDeactivatingAdminButNotLast_ShouldSucceed()
    {
        // Arrange
        var admin = TestDataBuilder.CreateValidUser(role: UserRole.Admin);
        var command = new DeactivateUserCommand(admin.Id, "Test reason");

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(admin.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(admin);

        _userRepositoryMock
            .Setup(x => x.CountActiveAdminsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(3); // Multiple admins

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        admin.IsActive.Should().BeFalse();
    }

    [Fact]
    public async Task Handle_WhenDeactivatingAlreadyInactiveUser_ShouldFail()
    {
        // Arrange
        var user = TestDataBuilder.CreateValidUser();
        user.Deactivate("Already deactivated", isLastAdmin: false);
        var command = new DeactivateUserCommand(user.Id, "Test reason");

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _userRepositoryMock
            .Setup(x => x.CountActiveAdminsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(2);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("User is already deactivated");
    }

    [Fact]
    public async Task Handle_ShouldCheckAdminCountOnlyForAdmins()
    {
        // Arrange
        var regularUser = TestDataBuilder.CreateValidUser(role: UserRole.User);
        var command = new DeactivateUserCommand(regularUser.Id, "Test reason");

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(regularUser.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(regularUser);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        // Should not check admin count for non-admin users
        _userRepositoryMock.Verify(
            x => x.CountActiveAdminsAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
