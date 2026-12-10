using DummyJson.Client.Configuration;
using Microsoft.Extensions.Configuration;

namespace DummyJson.ApiTests.Support;

/// <summary>All configuration for a test run, bound from appsettings.json and environment variables.</summary>
public sealed class TestSettings
{
    public ApiSettings Api { get; init; } = new();

    public CredentialsSettings Credentials { get; init; } = new();

    public void Validate()
    {
        Api.Validate();
        Credentials.Validate();
    }
}

public sealed class CredentialsSettings
{
    public string Username { get; init; } = string.Empty;

    public string Password { get; init; } = string.Empty;

    public int TokenExpiryMinutes { get; init; } = 30;

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            throw new InvalidOperationException("Credentials:Username and Credentials:Password must be configured.");
        }

        if (TokenExpiryMinutes <= 0)
        {
            throw new InvalidOperationException("Credentials:TokenExpiryMinutes must be greater than zero.");
        }
    }
}

/// <summary>
/// Loads settings once per test run. Any value can be overridden with an environment variable
/// prefixed <c>DUMMYJSON_</c>, using <c>__</c> as the section separator,
/// e.g. <c>DUMMYJSON_Credentials__Password</c>.
/// </summary>
public static class TestConfiguration
{
    public const string EnvironmentPrefix = "DUMMYJSON_";

    private static readonly Lazy<TestSettings> LazySettings = new(Load);

    public static TestSettings Settings => LazySettings.Value;

    private static TestSettings Load()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddEnvironmentVariables(EnvironmentPrefix)
            .Build();

        var settings = configuration.Get<TestSettings>()
            ?? throw new InvalidOperationException("appsettings.json could not be bound to TestSettings.");

        settings.Validate();
        return settings;
    }
}
