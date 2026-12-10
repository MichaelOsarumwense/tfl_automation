using DummyJson.ApiTests.Support;
using DummyJson.Client.Http;
using Reqnroll.BoDi;
using RestSharp;

namespace DummyJson.ApiTests.Hooks;

/// <summary>
/// Wires up dependencies. One <see cref="RestClient"/> (and its connection pool) is shared by the
/// whole run; each scenario gets its own <see cref="ApiClient"/> so requests are logged to the
/// correct scenario. Contexts and services are then injected into step classes by Reqnroll.
/// </summary>
[Binding]
public sealed class ApiHooks(IObjectContainer scenarioContainer)
{
    private static RestClient? sharedRestClient;

    [BeforeTestRun]
    public static void CreateSharedRestClient()
    {
        var api = TestConfiguration.Settings.Api;
        sharedRestClient = new RestClient(new RestClientOptions(api.BaseUrl)
        {
            Timeout = TimeSpan.FromSeconds(api.TimeoutSeconds),
            UserAgent = "dummyjson-api-tests",
        });
    }

    [AfterTestRun]
    public static void DisposeSharedRestClient() => sharedRestClient?.Dispose();

    [BeforeScenario(Order = 0)]
    public void RegisterScenarioDependencies()
    {
        var restClient = sharedRestClient
            ?? throw new InvalidOperationException("The shared RestClient was not created by the BeforeTestRun hook.");

        scenarioContainer.RegisterInstanceAs(TestConfiguration.Settings);

        var observer = scenarioContainer.Resolve<ScenarioApiObserver>();
        scenarioContainer.RegisterInstanceAs(new ApiClient(restClient, observer));
    }
}
