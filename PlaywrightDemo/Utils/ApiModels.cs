using System.Text.Json.Serialization;

namespace PlaywrightDemo.Utils;

public record NewUserPayload(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("job")] string Job);
