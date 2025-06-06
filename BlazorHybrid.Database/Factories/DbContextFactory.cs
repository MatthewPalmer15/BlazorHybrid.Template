using BlazorHybrid.Infrastructure.Encryption;
using Microsoft.EntityFrameworkCore;

namespace BlazorHybrid.Database.Factories;

public class IDbContextFactory(DbContextOptions<ApplicationDbContext> options, IEncryptionService encryptionService) : IDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext()
    {
        return new ApplicationDbContext(options, encryptionService);
    }
}
