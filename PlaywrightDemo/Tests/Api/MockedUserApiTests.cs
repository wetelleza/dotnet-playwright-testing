using System.Net;
using RestSharp;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;

namespace PlaywrightDemo.Tests.Api;

[TestFixture]
public class MockedUserApiTests
{
    private WireMockServer _server = null!;
    private RestClient _client = null!;

    [SetUp]
    public void SetUp()
    {
        _server = WireMockServer.Start();
        _client = new RestClient(_server.Urls[0]);
    }

    [TearDown]
    public void TearDown()
    {
        _client.Dispose();
        _server.Stop();
        _server.Dispose();
    }

    [Test]
    public async Task GetUser_WhenApiReturnsNotFound_HandlesGracefully()
    {
        _server
            .Given(Request.Create().WithPath("/api/users/999").UsingGet())
            .RespondWith(Response.Create().WithStatusCode(404));

        var response = await _client.ExecuteAsync(new RestRequest("/api/users/999"));

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public async Task GetUser_WhenApiIsSlow_StillReturnsExpectedBody()
    {
        _server
            .Given(Request.Create().WithPath("/api/users/1").UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(200)
                .WithHeader("Content-Type", "application/json")
                .WithBody("{\"data\":{\"id\":1,\"first_name\":\"Mocked\"}}")
                .WithDelay(200));

        var response = await _client.ExecuteAsync(new RestRequest("/api/users/1"));

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        StringAssert.Contains("Mocked", response.Content);
    }
}
