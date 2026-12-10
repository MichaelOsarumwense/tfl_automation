using DummyJson.ApiTests.Support;
using DummyJson.Client.Http;
using DummyJson.Client.Models.Auth;
using DummyJson.Client.Models.Users;

namespace DummyJson.ApiTests.Contexts;

/// <summary>Login and current-user state for one scenario.</summary>
public sealed class AuthContext
{
    public ApiResponse<LoginResponse>? LoginResponse { get; set; }

    public string? AccessToken { get; set; }

    public ApiResponse<User>? CurrentUserResponse { get; set; }

    public LoginResponse RequireLoggedInUser() => Stored.Get(LoginResponse, "login response").Body;

    public string RequireAccessToken() => Stored.Get(AccessToken, "access token");
}
