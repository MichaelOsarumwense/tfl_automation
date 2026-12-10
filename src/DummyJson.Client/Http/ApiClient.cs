using System.Diagnostics;
using System.Text.Json;
using RestSharp;

namespace DummyJson.Client.Http;

/// <summary>
/// Thin wrapper over RestSharp that standardises how requests are built, sent,
/// timed, reported and deserialised. Services call this; tests never touch RestSharp directly.
/// </summary>
public sealed class ApiClient(IRestClient restClient, IApiExchangeObserver? observer = null)
{
    public Task<ApiResponse<T>> GetAsync<T>(
        string resource,
        IEnumerable<KeyValuePair<string, string>>? query = null,
        string? bearerToken = null,
        CancellationToken cancellationToken = default)
        where T : class
        => SendAsync<T>(Method.Get, resource, body: null, query, bearerToken, cancellationToken);

    public Task<ApiResponse<T>> PostAsync<T>(
        string resource,
        object body,
        string? bearerToken = null,
        CancellationToken cancellationToken = default)
        where T : class
        => SendAsync<T>(Method.Post, resource, body, query: null, bearerToken, cancellationToken);

    public Task<ApiResponse<T>> PutAsync<T>(
        string resource,
        object body,
        string? bearerToken = null,
        CancellationToken cancellationToken = default)
        where T : class
        => SendAsync<T>(Method.Put, resource, body, query: null, bearerToken, cancellationToken);

    public Task<ApiResponse<T>> DeleteAsync<T>(
        string resource,
        string? bearerToken = null,
        CancellationToken cancellationToken = default)
        where T : class
        => SendAsync<T>(Method.Delete, resource, body: null, query: null, bearerToken, cancellationToken);

    private async Task<ApiResponse<T>> SendAsync<T>(
        Method method,
        string resource,
        object? body,
        IEnumerable<KeyValuePair<string, string>>? query,
        string? bearerToken,
        CancellationToken cancellationToken)
        where T : class
    {
        var request = new RestRequest(resource, method);

        foreach (var (name, value) in query ?? [])
        {
            request.AddQueryParameter(name, value);
        }

        // Serialise the body ourselves so the exact JSON sent is what gets logged.
        string? requestJson = null;
        if (body is not null)
        {
            requestJson = JsonSerializer.Serialize(body, body.GetType(), ApiJson.Options);
            request.AddStringBody(requestJson, ContentType.Json);
        }

        if (bearerToken is not null)
        {
            request.AddHeader(KnownHeaders.Authorization, $"Bearer {bearerToken}");
        }

        var stopwatch = Stopwatch.StartNew();
        var response = await restClient.ExecuteAsync(request, cancellationToken).ConfigureAwait(false);
        stopwatch.Stop();

        var url = response.ResponseUri ?? restClient.BuildUri(request);

        // StatusCode 0 means no HTTP response was received at all.
        if (response.StatusCode == 0)
        {
            throw new ApiTransportException(
                $"{method.ToString().ToUpperInvariant()} {url} did not receive a response ({response.ResponseStatus}): {response.ErrorMessage}",
                response.ErrorException);
        }

        var exchange = new ApiExchange(
            Method: method.ToString().ToUpperInvariant(),
            Url: url,
            RequestBody: requestJson,
            IsAuthenticated: bearerToken is not null,
            StatusCode: (int)response.StatusCode,
            ResponseBody: response.Content ?? string.Empty,
            Elapsed: stopwatch.Elapsed);

        observer?.OnExchange(exchange);

        return ApiResponse<T>.From(exchange);
    }
}
