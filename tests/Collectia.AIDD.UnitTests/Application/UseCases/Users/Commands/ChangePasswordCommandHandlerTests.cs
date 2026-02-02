using Collectia.AIDD.Application.Interfaces.Repositories;
using Collectia.AIDD.Application.Interfaces.Services;
using Collectia.AIDD.Application.UseCases.Users.Commands;
using Collectia.AIDD.UnitTests.Helpers;
using FluentAssertions;
using Moq;

namespace Collectia.AIDD.UnitTests.Application.UseCases.Users.Commands;

/// <summary>
/// Unit tests for ChangePasswordCommandHandler
/// Tests cover password change flow, validation, and error scenarios
/// </summary>
public class ChangePasswordCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<ICurrentUserService> _currentUserServiceMock;
    private readonly Mock<IPasswordHasher> _passwordHasherMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly ChangePasswordCommandHandler _handler;

    public ChangePasswordCommandHandlerTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _currentUserServiceMock = new Mock<ICurrentUserService>();
        _passwordHasherMock = new Mock<IPasswordHasher>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();

        _handler = new ChangePasswordCommandHandler(
            _userRepositoryMock.Object,
            _currentUserServiceMock.Object,
            _passwordHasherMock.Object,
            _unitOfWorkMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidData_ShouldChangePassword()
    {
        // Arrange
        var user = TestDataBuilder.CreateValidUser();
        var command = new ChangePasswordCommand(
            CurrentPassword: "OldPassword123!",
            NewPassword: "NewPassword123!",
            ConfirmNewPassword: "NewPassword123!");

        _currentUserServiceMock
            .Setup(x => x.UserId)
            .Returns(user.Id);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _passwordHasherMock
            .Setup(x => x.Verify(command.CurrentPassword, user.PasswordHash.Value))
            .Returns(true);

        _passwordHasherMock
            .Setup(x => x.Hash(command.NewPassword))
            .Returns("new_hashed_password");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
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
        var command = new ChangePasswordCommand(
            CurrentPassword: "OldPassword123!",
            NewPassword: "NewPassword123!",
            ConfirmNewPassword: "NewPassword123!");

        _currentUserServiceMock
            .Setup(x => x.UserId)
            .Returns(userId);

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
    public async Task Handle_WithIncorrectCurrentPassword_ShouldFail()
    {
        // Arrange
        var user = TestDataBuilder.CreateValidUser();
        var command = new ChangePasswordCommand(
            CurrentPassword: "WrongPassword123!",
            NewPassword: "NewPassword123!",
            ConfirmNewPassword: "NewPassword123!");

        _currentUserServiceMock
            .Setup(x => x.UserId)
            .Returns(user.Id);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _passwordHasherMock
            .Setup(x => x.Verify(command.CurrentPassword, user.PasswordHash.Value))
            .Returns(false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Current password is incorrect");
        _userRepositoryMock.Verify(
            x => x.Update(It.IsAny<User>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WhenNewPasswordDoesNotMatchConfirmation_ShouldFail()
    {
        // Arrange
        var user = TestDataBuilder.CreateValidUser();
        var command = new ChangePasswordCommand(
            CurrentPassword: "OldPassword123!",
            NewPassword: "NewPassword123!",
            ConfirmNewPassword: "DifferentPassword123!");

        _currentUserServiceMock
            .Setup(x => x.UserId)
            .Returns(user.Id);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _passwordHasherMock
            .Setup(x => x.Verify(command.CurrentPassword, user.PasswordHash.Value))
            .Returns(true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("New password and confirmation do not match");
        _userRepositoryMock.Verify(
            x => x.Update(It.IsAny<User>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldHashNewPasswordBeforeUpdate()
    {
        // Arrange
        var user = TestDataBuilder.CreateValidUser();
        var command = new ChangePasswordCommand(
            CurrentPassword: "OldPassword123!",
            NewPassword: "NewPassword123!",
            ConfirmNewPassword: "NewPassword123!");

        _currentUserServiceMock
            .Setup(x => x.UserId)
            .Returns(user.Id);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _passwordHasherMock
            .Setup(x => x.Verify(command.CurrentPassword, user.PasswordHash.Value))
            .Returns(true);

        _passwordHasherMock
            .Setup(x => x.Hash(command.NewPassword))
            .Returns("new_hashed_password");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        _passwordHasherMock.Verify(
            x => x.Hash(command.NewPassword),
            Times.Once);
    }
}
