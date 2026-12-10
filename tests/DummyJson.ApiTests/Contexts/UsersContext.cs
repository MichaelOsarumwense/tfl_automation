using DummyJson.Client.Http;
using DummyJson.Client.Models.Users;

namespace DummyJson.ApiTests.Contexts;

/// <summary>State for the Users feature within one scenario.</summary>
public sealed class UsersContext
{
    public ApiResponse<UsersPage<User>>? FilterResponse { get; set; }

    /// <summary>Every user's hair, used as an independent check on the filter endpoint's count.</summary>
    public ApiResponse<UsersPage<UserHair>>? AllUsersHairResponse { get; set; }

    /// <summary>Details collected from Given steps, assembled into the create request.</summary>
    public Dictionary<string, string> NewUserDetails { get; } = new(StringComparer.OrdinalIgnoreCase);

    public Dictionary<string, string> NewUserAddress { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>The exact request sent, kept so the response can be checked against it.</summary>
    public CreateUserRequest? CreateRequest { get; set; }

    public ApiResponse<User>? CreateResponse { get; set; }
}
