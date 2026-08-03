using System.Text.Json;
using PlaywrightDemo.Utils;
using Reqnroll;
using RestSharp;

namespace PlaywrightDemo.StepDefinitions.Api;

[Binding]
public class UserApiSteps : IDisposable
{
    private ReqResApiClient _client = null!;
    private RestResponse _response = null!;

    [Given("the ReqRes API client")]
    public void GivenTheReqResApiClient() => _client = new ReqResApiClient();

    [When(@"I request the user with id (\d+)")]
    public async Task WhenIRequestTheUserWithId(int id) => _response = await _client.GetUserAsync(id);

    [When(@"I create a user from test data ""(.*)""")]
    public async Task WhenICreateAUserFromTestData(string fixtureName)
    {
        var payload = TestDataLoader.Load<NewUserPayload>(fixtureName);
        _response = await _client.CreateUserAsync(payload);
    }

    [Then(@"the response status code should be (\d+)")]
    public void ThenTheResponseStatusCodeShouldBe(int code) =>
        Assert.That((int)_response.StatusCode, Is.EqualTo(code));

    [Then(@"the response user id should be (\d+)")]
    public void ThenTheResponseUserIdShouldBe(int id)
    {
        using var json = JsonDocument.Parse(_response.Content!);
        Assert.That(json.RootElement.GetProperty("data").GetProperty("id").GetInt32(), Is.EqualTo(id));
    }

    [Then(@"the response name should be ""(.*)""")]
    public void ThenTheResponseNameShouldBe(string name)
    {
        using var json = JsonDocument.Parse(_response.Content!);
        Assert.That(json.RootElement.GetProperty("name").GetString(), Is.EqualTo(name));
    }

    public void Dispose() => _client.Dispose();
}
