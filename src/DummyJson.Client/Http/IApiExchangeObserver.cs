namespace DummyJson.Client.Http;

/// <summary>
/// Notified after every HTTP exchange. Keeps the client free of any test-framework
/// dependency while still letting the test layer log and track requests.
/// </summary>
public interface IApiExchangeObserver
{
    void OnExchange(ApiExchange exchange);
}
