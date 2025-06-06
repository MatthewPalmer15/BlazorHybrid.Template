using BlazorHybrid.Application.System.Commands;
using BlazorHybrid.Application.Tests.Mocking;
using BlazorHybrid.Database;
using System.Diagnostics;

namespace BlazorHybrid.Application.Tests.Load;

[TestClass]
public class SettingsTests
{
    private ApplicationDbContext _context;
    private SaveSettingCommand.Handler _handler;

    public TestContext TestContext { get; set; }

    [TestInitialize]
    public void Setup()
    {
        _context = TestApplicationDbContextFactory.Create();
        _handler = new SaveSettingCommand.Handler(_context);
    }

    [TestMethod]
    public async Task SaveSettingCommand_ShouldBeUnderThreeSeconds()
    {
        var command = new SaveSettingCommand { Key = "TestKey", Value = "TestValue" };

        var stopwatch = Stopwatch.StartNew();
        var result = await _handler.Handle(command);
        stopwatch.Stop();

        TestContext.WriteLine($"SaveSettingCommand took {stopwatch.Elapsed.TotalSeconds} seconds");

        Assert.IsNotNull(result);
        Assert.IsTrue(stopwatch.Elapsed < TimeSpan.FromSeconds(2), $"Took too long: {stopwatch.Elapsed.TotalSeconds} seconds");
    }
}