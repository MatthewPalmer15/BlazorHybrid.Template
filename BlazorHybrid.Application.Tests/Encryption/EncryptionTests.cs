using BlazorHybrid.Database;
using BlazorHybrid.Infrastructure.Encryption;

namespace BlazorHybrid.Application.Tests.Encryption;

[TestClass]
public class EncryptionTests
{
    private ApplicationDbContext _context;
    private IEncryptionService _encryptionService;

    [TestInitialize]
    public void Setup()
    {
        _encryptionService = new EncryptionService();
    }

    [TestMethod]
    public async Task Encryption_ShouldBeEasilyDone()
    {
        var value = "This is a test string";

        var encryptedValue = _encryptionService.Encrypt(value);
        var decryptedValue = _encryptionService.Decrypt(encryptedValue);

        Assert.AreEqual(value, decryptedValue);
    }
}