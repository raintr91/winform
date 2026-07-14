using System.Net.Http.Json;
using System.Text.Json;

namespace Line.Common.Http;

public class ApiClientBase
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    protected readonly HttpClient HttpClient;

    protected ApiClientBase(HttpClient httpClient)
    {
        HttpClient = httpClient;
    }

    protected async Task<TData> PostEnvelopeAsync<TData>(
        string path,
        object body,
        CancellationToken cancellationToken = default)
    {
        using var response = await HttpClient.PostAsJsonAsync(path, body, JsonOptions, cancellationToken);
        response.EnsureSuccessStatusCode();
        var envelope = await response.Content.ReadFromJsonAsync<ApiEnvelope<TData>>(JsonOptions, cancellationToken)
            ?? throw new InvalidOperationException("Empty API response");

        if (!envelope.Success)
        {
            throw new InvalidOperationException(envelope.Message ?? "API request failed");
        }

        if (envelope.Data is null)
        {
            throw new InvalidOperationException("API response missing data");
        }

        return envelope.Data;
    }
}
