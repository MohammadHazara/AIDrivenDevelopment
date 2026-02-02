using Collectia.AIDD.Application.Interfaces.Repositories;
using Collectia.AIDD.Application.UseCases.Authentication.Queries;
using Collectia.AIDD.UnitTests.Helpers;
using FluentAssertions;
using Moq;

namespace Collectia.AIDD.UnitTests.Application.UseCases.Authentication.Queries;

/// <summary>
/// Unit tests for GetCurrentUserQueryHandler
/// Tests cover current user retrieval and error scenarios
/// </summary>
public class GetCurrentUserQueryHandlerTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly GetCurrentUserQueryHandler _handler;

    public GetCurrentUserQueryHandlerTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _handler = new GetCurrentUserQueryHandler(_userRepositoryMock.Object);
    }

    [Fact]
    public async Task Handle_WithExistingUser_ShouldReturnUser()
    {
        // Arrange
        var user = TestDataBuilder.CreateValidUser();
        var query = new GetCurrentUserQuery { UserId = user.Id };

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Id.Should().Be(user.Id);
        result.Value.Email.Should().Be(user.Email.Value);
        result.Value.FirstName.Should().Be(user.FirstName);
        result.Value.LastName.Should().Be(user.LastName);
        result.Value.Role.Should().Be(user.Role);
    }

    [Fact]
    public async Task Handle_WithNonExistentUser_ShouldFail()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var query = new GetCurrentUserQuery { UserId = userId };

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("User not found");
    }

    [Fact]
    public async Task Handle_ShouldCallRepositoryOnce()
    {
        // Arrange
        var user = TestDataBuilder.CreateValidUser();
        var query = new GetCurrentUserQuery { UserId = user.Id };

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        await _handler.Handle(query, CancellationToken.None);

        // Assert
        _userRepositoryMock.Verify(
            x => x.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WithAdminUser_ShouldReturnWithAdminRole()
    {
        // Arrange
        var admin = TestDataBuilder.CreateValidUser(role: UserRole.Admin);
        var query = new GetCurrentUserQuery { UserId = admin.Id };

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(admin.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(admin);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Role.Should().Be(UserRole.Admin);
    }
}
