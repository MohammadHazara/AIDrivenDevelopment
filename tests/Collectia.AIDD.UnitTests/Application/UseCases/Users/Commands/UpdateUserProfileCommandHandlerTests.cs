using Collectia.AIDD.Application.Interfaces.Repositories;
using Collectia.AIDD.Application.Interfaces.Services;
using Collectia.AIDD.Application.UseCases.Users.Commands;
using Collectia.AIDD.UnitTests.Helpers;
using FluentAssertions;
using Moq;

namespace Collectia.AIDD.UnitTests.Application.UseCases.Users.Commands;

/// <summary>
/// Unit tests for UpdateUserProfileCommandHandler
/// Tests cover profile update flow, validation, and error scenarios
/// </summary>
public class UpdateUserProfileCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<ICurrentUserService> _currentUserServiceMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly UpdateUserProfileCommandHandler _handler;

    public UpdateUserProfileCommandHandlerTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _currentUserServiceMock = new Mock<ICurrentUserService>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();

        _handler = new UpdateUserProfileCommandHandler(
            _userRepositoryMock.Object,
            _currentUserServiceMock.Object,
            _unitOfWorkMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidData_ShouldUpdateProfile()
    {
        // Arrange
        var user = TestDataBuilder.CreateValidUser(firstName: "Old", lastName: "Name");
        var command = new UpdateUserProfileCommand(
            FirstName: "New",
            LastName: "Profile");

        _currentUserServiceMock
            .Setup(x => x.UserId)
            .Returns(user.Id);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.FirstName.Should().Be("New");
        result.Value.LastName.Should().Be("Profile");
        result.Value.Email.Should().Be(user.Email.Value);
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
        var command = new UpdateUserProfileCommand(
            FirstName: "New",
            LastName: "Name");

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
    public async Task Handle_WithEmptyFirstName_ShouldFail()
    {
        // Arrange
        var user = TestDataBuilder.CreateValidUser();
        var command = new UpdateUserProfileCommand(
            FirstName: "",
            LastName: "ValidName");

        _currentUserServiceMock
            .Setup(x => x.UserId)
            .Returns(user.Id);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("First name is required");
        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WithEmptyLastName_ShouldFail()
    {
        // Arrange
        var user = TestDataBuilder.CreateValidUser();
        var command = new UpdateUserProfileCommand(
            FirstName: "ValidName",
            LastName: "   ");

        _currentUserServiceMock
            .Setup(x => x.UserId)
            .Returns(user.Id);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Last name is required");
    }

    [Fact]
    public async Task Handle_WithTooLongFirstName_ShouldFail()
    {
        // Arrange
        var user = TestDataBuilder.CreateValidUser();
        var command = new UpdateUserProfileCommand(
            FirstName: new string('A', 101), // 101 characters
            LastName: "ValidName");

        _currentUserServiceMock
            .Setup(x => x.UserId)
            .Returns(user.Id);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("cannot exceed 100 characters");
    }

    [Fact]
    public async Task Handle_ShouldTrimWhitespace()
    {
        // Arrange
        var user = TestDataBuilder.CreateValidUser();
        var command = new UpdateUserProfileCommand(
            FirstName: "  John  ",
            LastName: "  Doe  ");

        _currentUserServiceMock
            .Setup(x => x.UserId)
            .Returns(user.Id);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.FirstName.Should().Be("John");
        result.Value.LastName.Should().Be("Doe");
    }

    [Fact]
    public async Task Handle_ShouldReturnCompletUserDto()
    {
        // Arrange
        var user = TestDataBuilder.CreateValidUser();
        var command = new UpdateUserProfileCommand(
            FirstName: "Updated",
            LastName: "Name");

        _currentUserServiceMock
            .Setup(x => x.UserId)
            .Returns(user.Id);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Id.Should().Be(user.Id);
        result.Value.Email.Should().Be(user.Email.Value);
        result.Value.Role.Should().Be(user.Role);
        result.Value.IsActive.Should().Be(user.IsActive);
        result.Value.CreatedAt.Should().Be(user.CreatedAt);
    }
}
