using System.Globalization;
using DummyJson.Client.Endpoints;
using DummyJson.Client.Http;
using DummyJson.Client.Models.Users;

namespace DummyJson.Client.Services;

/// <summary>Operations on the /users resource.</summary>
public sealed class UsersService(ApiClient api)
{
    /// <summary>DummyJSON returns every matching record when <c>limit=0</c>.</summary>
    public const int AllRecords = 0;

    /// <summary>GET /users/filter. Returns all matches by default so counts are not capped by paging.</summary>
    public Task<ApiResponse<UsersPage<User>>> FilterAsync(string key, string value, int limit = AllRecords)
        => api.GetAsync<UsersPage<User>>(
            ApiRoutes.Users.Filter,
            [new("key", key), new("value", value), new("limit", limit.ToString(CultureInfo.InvariantCulture))]);

    /// <summary>GET /users returning only id and hair for every user (keeps the payload small).</summary>
    public Task<ApiResponse<UsersPage<UserHair>>> GetAllHairAsync()
        => api.GetAsync<UsersPage<UserHair>>(
            ApiRoutes.Users.All,
            [new("limit", AllRecords.ToString(CultureInfo.InvariantCulture)), new("select", "hair")]);

    public Task<ApiResponse<User>> AddAsync(CreateUserRequest request)
        => api.PostAsync<User>(ApiRoutes.Users.Add, request);
}
