using BlazorHybrid.Database;
using BlazorHybrid.Database.Factories;
using BlazorHybrid.Infrastructure.Encryption;
using Microsoft.EntityFrameworkCore;

namespace BlazorHybrid.Application.Tests.Mocking
{
    public static class TestApplicationDbContextFactory
    {
        public static ApplicationDbContext Create()
        {
            var factory = new IDbContextFactory(new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options, new EncryptionService());

            return factory.CreateDbContext();
        }
    }
}
