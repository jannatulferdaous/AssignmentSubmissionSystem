using AssignmentSubmissionSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AssignmentSubmissionSystem.Tests.TestHelpers;

public static class TestDbContextFactory
{
    /// <summary>
    /// A fresh in-memory database per call (unique name via Guid), so tests
    /// never see each other's data even when run in parallel.
    /// </summary>
    public static AppDbContext Create()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }
}
