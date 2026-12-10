using System.Text.RegularExpressions;
using DummyJson.Client.Http;
using Reqnroll;

namespace DummyJson.ApiTests.Support;

/// <summary>
/// Writes each HTTP exchange to the
/// scenario output (shown in the test results and HTML report). Credentials and tokens are masked.
/// </summary>
public sealed partial class ScenarioApiLogger(IReqnrollOutputHelper output)
{
    private const int MaxLoggedBodyLength = 1500;

    public void OnExchange(ApiExchange exchange)
    {
        var auth = exchange.IsAuthenticated ? " [Bearer ***]" : string.Empty;
        output.WriteLine(
            $"{exchange.Method} {exchange.Url}{auth} -> {exchange.StatusCode} ({exchange.Elapsed.TotalMilliseconds:F0} ms)");

        if (exchange.RequestBody is not null)
        {
            output.WriteLine($"  Request:  {Sanitise(exchange.RequestBody)}");
        }

        output.WriteLine($"  Response: {Sanitise(exchange.ResponseBody)}");
    }

    private static string Sanitise(string body)
    {
        var masked = SensitiveValue().Replace(body, "\"$1\":\"***\"");
        return masked.Length <= MaxLoggedBodyLength
            ? masked
            : $"{masked[..MaxLoggedBodyLength]}... [truncated, {masked.Length} chars]";
    }

    [GeneratedRegex("\"(password|accessToken|refreshToken)\"\\s*:\\s*\"[^\"]*\"", RegexOptions.IgnoreCase)]
    private static partial Regex SensitiveValue();
}
