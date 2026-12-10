namespace DummyJson.Client.Models.Auth;

/// <summary>POST /auth/login request.</summary>
public sealed record LoginRequest(string Username, string Password, int? ExpiresInMins = null);

/// <summary>POST /auth/login response: the user's identity plus a token pair.</summary>
public sealed record LoginResponse(
    int Id,
    string Username,
    string Email,
    string FirstName,
    string LastName,
    string Gender,
    string AccessToken,
    string RefreshToken);
