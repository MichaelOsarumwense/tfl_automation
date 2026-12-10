using System.Text.Json;
using DummyJson.Client.Models.Common;

namespace DummyJson.Client.Http;

/// <summary>
/// A typed API response. Successful responses are deserialised into <typeparamref name="T"/>;
/// JSON error responses into <see cref="ApiError"/> when possible. The raw <see cref="Exchange"/> is always available.
/// </summary>
public sealed class ApiResponse<T>
    where T : class
{
    private ApiResponse(ApiExchange exchange, T? data, ApiError? error)
    {
        Exchange = exchange;
        Data = data;
        Error = error;
    }

    public ApiExchange Exchange { get; }

    public int StatusCode => Exchange.StatusCode;

    public bool IsSuccess => Exchange.IsSuccess;

    /// <summary>The deserialised body, or <c>null</c> if the request was unsuccessful.</summary>
    public T? Data { get; }

    /// <summary>The parsed error body, or <c>null</c> when there is no parseable error body.</summary>
    public ApiError? Error { get; }

    /// <summary>The deserialised body; throws with HTTP request details if there is none.</summary>
    public T Body => Data ?? throw new ApiContractException(
        $"Expected a {typeof(T).Name} body but {Exchange.Method} {Exchange.Url} returned HTTP {StatusCode}.");

    internal static ApiResponse<T> From(ApiExchange exchange)
    {
        if (string.IsNullOrWhiteSpace(exchange.ResponseBody))
        {
            return new ApiResponse<T>(exchange, null, null);
        }

        try
        {
            return exchange.IsSuccess
                ? new ApiResponse<T>(exchange, JsonSerializer.Deserialize<T>(exchange.ResponseBody, ApiJson.Options), null)
                : new ApiResponse<T>(exchange, null, JsonSerializer.Deserialize<ApiError>(exchange.ResponseBody, ApiJson.Options));
        }
        catch (JsonException) when (!exchange.IsSuccess)
        {
            return new ApiResponse<T>(exchange, null, null);
        }
        catch (JsonException ex)
        {
            // The inner exception names the failing JSON path (e.g. $.price) but not the body's values.
            throw new ApiContractException(
                $"{exchange.Method} {exchange.Url} returned HTTP {exchange.StatusCode} with a body that could not be deserialised.",
                ex);
        }
    }
}
