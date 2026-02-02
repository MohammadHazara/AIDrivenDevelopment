using Collectia.AIDD.Application.Interfaces.Repositories;
using Collectia.AIDD.Application.UseCases.Users.Queries;
using Collectia.AIDD.UnitTests.Helpers;
using FluentAssertions;
using Moq;

namespace Collectia.AIDD.UnitTests.Application.UseCases.Users.Queries;

/// <summary>
/// Unit tests for GetUserByIdQueryHandler
/// Tests cover user retrieval and error scenarios
/// </summary>
public class GetUserByIdQueryHandlerTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly GetUserByIdQueryHandler _handler;

    public GetUserByIdQueryHandlerTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _handler = new GetUserByIdQueryHandler(_userRepositoryMock.Object);
    }

    [Fact]
    public async Task Handle_WithExistingUserId_ShouldReturnUser()
    {
        // Arrange
        var user = TestDataBuilder.CreateValidUser();
        var query = new GetUserByIdQuery(user.Id);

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
        result.Value.IsActive.Should().Be(user.IsActive);
    }

    [Fact]
    public async Task Handle_WithNonExistentUserId_ShouldFail()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var query = new GetUserByIdQuery(userId);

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
    public async Task Handle_ShouldMapAllUserProperties()
    {
        // Arrange
        var user = TestDataBuilder.CreateValidUser();
        user.Deactivate("Test", false);
        user.Activate(); // To set UpdatedAt
        
        var query = new GetUserByIdQuery(user.Id);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.CreatedAt.Should().Be(user.CreatedAt);
        result.Value.UpdatedAt.Should().Be(user.UpdatedAt);
    }

    [Fact]
    public async Task Handle_WithDeactivatedUser_ShouldIncludeDeactivationInfo()
    {
        // Arrange
        var user = TestDataBuilder.CreateValidUser();
        user.Deactivate("Account suspended", false);
        
        var query = new GetUserByIdQuery(user.Id);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.IsActive.Should().BeFalse();
        result.Value.DeactivatedAt.Should().NotBeNull();
    }
}
