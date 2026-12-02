using System.Net.Http.Json;

namespace Kanban_AKM.Tests.Helpers;

public static class HttpClientHelper
{
    public static Task<HttpResponseMessage> PostJsonAsync<TRequest>(
        HttpClient client,
        string requestUri,
        TRequest request,
        CancellationToken cancellationToken = default)
    {
        return client.PostAsJsonAsync(requestUri, request, cancellationToken);
    }

    public static Task<HttpResponseMessage> PutJsonAsync<TRequest>(
        HttpClient client,
        string requestUri,
        TRequest request,
        CancellationToken cancellationToken = default)
    {
        return client.PutAsJsonAsync(requestUri, request, cancellationToken);
    }

    public static Task<HttpResponseMessage> DeleteAsync(
        HttpClient client,
        string requestUri,
        CancellationToken cancellationToken = default)
    {
        return client.DeleteAsync(requestUri, cancellationToken);
    }

    public static async Task<TResponse> GetJsonAsync<TResponse>(
        HttpClient client,
        string requestUri,
        CancellationToken cancellationToken = default)
    {
        using var response = await client.GetAsync(requestUri, cancellationToken);
        response.EnsureSuccessStatusCode();

        return await ReadJsonAsync<TResponse>(response, cancellationToken);
    }

    public static async Task<TResponse> ReadJsonAsync<TResponse>(
        HttpResponseMessage response,
        CancellationToken cancellationToken = default)
    {
        var result = await response.Content.ReadFromJsonAsync<TResponse>(cancellationToken);

        return result
            ?? throw new InvalidOperationException(
                $"The response did not contain a JSON value of type {typeof(TResponse).Name}.");
    }
}
