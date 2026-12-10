using System.Text.Json.Serialization;

namespace DummyJson.Client.Models.Users;

/// <summary>
/// A DummyJSON user (only the fields this suite uses are modelled; unknown fields are ignored).
/// Records give value equality, so nested objects such as <see cref="Address"/> can be compared directly.
/// </summary>
public sealed record User(
    int Id,
    string FirstName,
    string LastName,
    int Age,
    string Gender,
    string Username,
    Hair Hair,
    Address Address);

public sealed record Hair(string Color, string Type);

public sealed record Address(
    [property: JsonPropertyName("address")] string Street,
    string City,
    string State,
    string StateCode,
    string PostalCode,
    Coordinates Coordinates,
    string Country);

public sealed record Coordinates(decimal Lat, decimal Lng);

/// <summary>Projection returned when requesting users with <c>select=hair</c>.</summary>
public sealed record UserHair(int Id, Hair Hair);

/// <summary>A page of users, as returned by GET /users and GET /users/filter.</summary>
public sealed record UsersPage<TUser>(IReadOnlyList<TUser> Users, int Total, int Skip, int Limit);

/// <summary>POST /users/add request.</summary>
public sealed record CreateUserRequest(
    string FirstName,
    string LastName,
    int Age,
    string Gender,
    Hair Hair,
    Address Address);
