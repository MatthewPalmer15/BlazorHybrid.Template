using BlazorHybrid.Application.Tests.Mocking;
using BlazorHybrid.Database;
using BlazorHybrid.Database.Entities.System;
using Microsoft.EntityFrameworkCore;

namespace BlazorHybrid.Application.Tests.Integration;


[TestClass]
public class DbContextEncryptionTests
{
    private ApplicationDbContext _context;

    [TestInitialize]
    public void Setup()
    {
        _context = TestApplicationDbContextFactory.Create();
    }

    [TestMethod]
    public async Task Encryption_ShouldBeEasilyDone()
    {
        _context.Settings.Add(new Setting { Key = "TestKey", Value = "TestValue", IsSystemManaged = true });
        await _context.SaveChangesAsync();

        var setting = await _context.Settings.FirstOrDefaultAsync(x => x.Key == "TestKey");

        Assert.IsNotNull(setting);
        Assert.AreEqual(setting.Value, "TestValue");
    }
}