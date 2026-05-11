using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AnroveTeledoc.IntegrationTests.Infrastructure;

public static class HttpResponseMessageExtensions
{
    public static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public static async Task<T> ReadResultAsync<T>(
        this HttpResponseMessage response,
        CancellationToken ct = default)
    {
        string content = await response.Content.ReadAsStringAsync(ct);
        response.EnsureSuccessStatusCode();

        using JsonDocument document = JsonDocument.Parse(content);
        JsonElement root = document.RootElement;

        if (root.TryGetProperty("isError", out JsonElement isError) && isError.GetBoolean())
        {
            throw new InvalidOperationException(content);
        }

        T? result = root.GetProperty("result").Deserialize<T>(JsonOptions);

        return result ?? throw new InvalidOperationException("Response result is empty.");
    }

    public static async Task<ErrorResponse> ReadErrorAsync(
        this HttpResponseMessage response,
        HttpStatusCode expectedStatusCode,
        CancellationToken ct = default)
    {
        Assert.Equal(expectedStatusCode, response.StatusCode);

        string content = await response.Content.ReadAsStringAsync(ct);
        using JsonDocument document = JsonDocument.Parse(content);
        JsonElement error = document.RootElement.GetProperty("error");

        List<ErrorMessageResponse> messages = error
            .GetProperty("messages")
            .EnumerateArray()
            .Select(message => new ErrorMessageResponse(
                Code: message.GetProperty("code").GetString() ?? string.Empty,
                InvalidField: message.TryGetProperty("invalidField", out JsonElement invalidField)
                    ? invalidField.GetString()
                    : null))
            .ToList();

        return new ErrorResponse(
            Type: error.GetProperty("type").GetString() ?? string.Empty,
            Messages: messages);
    }

    public static Task<HttpResponseMessage> PostAsJsonAsync<TValue>(
        this HttpClient client,
        string requestUri,
        TValue value,
        CancellationToken ct = default) =>
        client.PostAsync(new Uri(requestUri, UriKind.Relative), JsonContent.Create(value, options: JsonOptions), ct);

    public static Task<HttpResponseMessage> PutAsJsonAsync<TValue>(
        this HttpClient client,
        string requestUri,
        TValue value,
        CancellationToken ct = default) =>
        client.PutAsync(new Uri(requestUri, UriKind.Relative), JsonContent.Create(value, options: JsonOptions), ct);
}

public sealed record ErrorResponse(string Type, IReadOnlyList<ErrorMessageResponse> Messages);

public sealed record ErrorMessageResponse(string Code, string? InvalidField);
