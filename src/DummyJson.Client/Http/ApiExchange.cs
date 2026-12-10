namespace DummyJson.Client.Http;

/// <summary>
/// A raw record of one HTTP request/response pair. Used for logging, reporting and
/// assertions that are independent of the typed response model (e.g. status code checks).
/// </summary>
public sealed record ApiExchange(
    string Method,
    Uri Url,
    string? RequestBody,
    bool IsAuthenticated,
    int StatusCode,
    string ResponseBody,
    TimeSpan Elapsed)
{
    public bool IsSuccess => StatusCode is >= 200 and <= 299;
}
