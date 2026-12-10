namespace DummyJson.Client.Configuration;

/// <summary>Connection settings for the DummyJSON API.</summary>
public sealed class ApiSettings
{
    public string BaseUrl { get; init; } = string.Empty;

    public int TimeoutSeconds { get; init; } = 30;

    public void Validate()
    {
        if (!Uri.TryCreate(BaseUrl, UriKind.Absolute, out _))
        {
            throw new InvalidOperationException($"Api:BaseUrl must be an absolute URL but was '{BaseUrl}'.");
        }

        if (TimeoutSeconds <= 0)
        {
            throw new InvalidOperationException("Api:TimeoutSeconds must be greater than zero.");
        }
    }
}
