using PlaywrightDemo.Config;
using RestSharp;

namespace PlaywrightDemo.Utils;

public class ReqResApiClient : IDisposable
{
    private readonly RestClient _client;

    public ReqResApiClient(string? baseUrl = null)
    {
        baseUrl ??= TestSettings.ReqResBaseUrl;
        var apiKey = Environment.GetEnvironmentVariable("REQRES_API_KEY")
            ?? throw new InvalidOperationException(
                "REQRES_API_KEY is not set. Get a free key at https://reqres.in and set it as an environment variable.");

        _client = new RestClient(new RestClientOptions(baseUrl));
        _client.AddDefaultHeader("x-api-key", apiKey);
    }

    public Task<RestResponse> GetUserAsync(int id)
    {
        return _client.ExecuteAsync(new RestRequest($"users/{id}"));
    }

    public Task<RestResponse> CreateUserAsync(object body)
    {
        var request = new RestRequest("users").AddJsonBody(body);
        return _client.ExecuteAsync(request, Method.Post);
    }

    public void Dispose() => _client.Dispose();
}
