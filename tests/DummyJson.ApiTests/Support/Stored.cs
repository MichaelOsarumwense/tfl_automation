namespace DummyJson.ApiTests.Support;

/// <summary>
/// Reads a value stored earlier in the scenario, failing with a helpful message if an
/// earlier step that should have stored it is missing.
/// </summary>
public static class Stored
{
    public static T Get<T>(T? value, string description)
        where T : class
        => value ?? throw new InvalidOperationException(
            $"No {description} has been stored in this scenario. Check that the step which produces it runs first.");
}
