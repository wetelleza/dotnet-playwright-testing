using System.Text.Json;

namespace PlaywrightDemo.Utils;

public static class TestDataLoader
{
    private static readonly string BasePath = Path.Combine(AppContext.BaseDirectory, "TestData");
    private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    public static T Load<T>(string fixtureName)
    {
        var path = Path.Combine(BasePath, $"{fixtureName}.json");
        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<T>(json, Options)
            ?? throw new InvalidOperationException($"Could not deserialize test data fixture: {fixtureName}");
    }
}
