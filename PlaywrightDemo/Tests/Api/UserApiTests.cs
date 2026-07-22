using System.Net;
using System.Text.Json;
using PlaywrightDemo.Utils;

namespace PlaywrightDemo.Tests.Api;

[TestFixture]
public class UserApiTests
{
    private ReqResApiClient _client = null!;

    [SetUp]
    public void SetUp() => _client = new ReqResApiClient();

    [TearDown]
    public void TearDown() => _client.Dispose();

    [Test]
    public async Task GetUser_WithValidId_ReturnsOk()
    {
        var response = await _client.GetUserAsync(2);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        using var json = JsonDocument.Parse(response.Content!);
        Assert.That(json.RootElement.GetProperty("data").GetProperty("id").GetInt32(), Is.EqualTo(2));
    }

    [Test]
    public async Task CreateUser_WithValidBody_ReturnsCreated()
    {
        var response = await _client.CreateUserAsync(new { name = "morpheus", job = "leader" });

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));

        using var json = JsonDocument.Parse(response.Content!);
        Assert.That(json.RootElement.GetProperty("name").GetString(), Is.EqualTo("morpheus"));
    }
}
