using System.Text.Json;
using System.Text.Json.Serialization;

namespace DummyJson.Client.Http;

/// <summary>Single source of truth for how request and response bodies are (de)serialised.</summary>
public static class ApiJson
{
    /// <summary>camelCase, case-insensitive reads, and null properties omitted from request bodies.</summary>
    public static JsonSerializerOptions Options { get; } = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };
}
