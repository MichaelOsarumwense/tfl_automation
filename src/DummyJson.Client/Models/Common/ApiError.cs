namespace DummyJson.Client.Models.Common;

/// <summary>Error body returned by DummyJSON, e.g. <c>{"message":"Invalid credentials"}</c>.</summary>
public sealed record ApiError(string Message);
