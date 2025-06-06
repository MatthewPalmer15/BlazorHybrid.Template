using BlazorHybrid.Application.System.Commands;
using BlazorHybrid.Application.Tests.Mocking;
using BlazorHybrid.Database;

namespace BlazorHybrid.Application.Tests.Unit;

[TestClass]
public class SettingsTests
{
    private ApplicationDbContext _context;
    private SaveSettingCommand.Handler _handler;

    [TestInitialize]
    public void Setup()
    {
        _context = TestApplicationDbContextFactory.Create();
        _handler = new SaveSettingCommand.Handler(_context);
    }

    [TestMethod]
    public async Task SaveSettingCommand_ShouldFail_WhenKeyIsEmpty()
    {
        var command = new SaveSettingCommand { Key = "", Value = "123" };

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.IsNotNull(result);
        Assert.IsFalse(result.Success); // cleaner
    }
}