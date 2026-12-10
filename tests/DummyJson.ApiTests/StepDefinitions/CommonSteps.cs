using DummyJson.ApiTests.Support;

namespace DummyJson.ApiTests.StepDefinitions;

/// <summary>Steps that apply to any response: they check the most recent HTTP exchange.</summary>
[Binding]
public sealed class CommonSteps(ScenarioApiObserver observer)
{
    [Then("the response status code should be {int}")]
    public void ThenTheResponseStatusCodeShouldBe(int expected)
    {
        var last = observer.LastExchange ?? throw new InvalidOperationException("No request has been made.");
        Assert.That(
            last.StatusCode,
            Is.EqualTo(expected),
            $"{last.Method} {last.Url} returned an unexpected status code. See the scenario output for the response details.");
    }
}
