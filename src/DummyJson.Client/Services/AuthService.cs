using DummyJson.Client.Endpoints;
using DummyJson.Client.Http;
using DummyJson.Client.Models.Auth;
using DummyJson.Client.Models.Users;

namespace DummyJson.Client.Services;

/// <summary>Operations on the /auth resource.</summary>
public sealed class AuthService(ApiClient api)
{
    public Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request)
        => api.PostAsync<LoginResponse>(ApiRoutes.Auth.Login, request);

    /// <param name="accessToken">Bearer token; pass <c>null</c> to send an unauthenticated request.</param>
    public Task<ApiResponse<User>> GetCurrentUserAsync(string? accessToken)
        => api.GetAsync<User>(ApiRoutes.Auth.CurrentUser, bearerToken: accessToken);
}
