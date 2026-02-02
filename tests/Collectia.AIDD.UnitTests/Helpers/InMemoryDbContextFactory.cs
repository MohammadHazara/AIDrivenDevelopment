using Collectia.AIDD.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Collectia.AIDD.UnitTests.Helpers;

/// <summary>
/// Factory for creating in-memory database contexts for testing
/// </summary>
public static class InMemoryDbContextFactory
{
    /// <summary>
    /// Creates a new ApplicationDbContext with an in-memory database
    /// Each call creates a unique database instance for test isolation
    /// </summary>
    public static ApplicationDbContext Create()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new ApplicationDbContext(options);
        context.Database.EnsureCreated();

        return context;
    }

    /// <summary>
    /// Creates a new ApplicationDbContext with a named in-memory database
    /// Use this when you need to share a database across multiple contexts
    /// </summary>
    public static ApplicationDbContext CreateNamed(string databaseName)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;

        var context = new ApplicationDbContext(options);
        context.Database.EnsureCreated();

        return context;
    }
}
