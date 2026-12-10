using DummyJson.Client.Http;

namespace DummyJson.ApiTests.Support;

public sealed class ScenarioApiObserver(ScenarioApiLogger logger) : IApiExchangeObserver
{
    public ApiExchange? LastExchange { get; private set; }

    public void OnExchange(ApiExchange exchange)
    {
        LastExchange = exchange;
        logger.OnExchange(exchange);
    }
}
